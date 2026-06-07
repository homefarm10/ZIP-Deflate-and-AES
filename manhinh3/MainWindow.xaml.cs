// gộp nhiều file r nén r mã hóa sử dụng mã hóa song song

using manhinh3;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace manhinh3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        AESZIP aeszip = new AESZIP();


        //byte[] keyBytes = Encoding.UTF8.GetBytes("1234567890ABCDEF"); // ví dụ key



        // ============================================
        // 1) Chọn nhiều file
        // ============================================
        private void BtnChooseFiles_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Multiselect = true;
            dialog.Filter = "All Files|*.*";

            if (dialog.ShowDialog() == true)
            {
                txtPath.Text = string.Join("\n", dialog.FileNames);
            }
        }
        private void BtnChooseFolder_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.ValidateNames = false;
            dlg.CheckFileExists = false;
            dlg.CheckPathExists = true;
            dlg.FileName = "Chọn folder";

            if (dlg.ShowDialog() == true)
            {
                string folder = System.IO.Path.GetDirectoryName(dlg.FileName);
                txtPath.Text += folder + Environment.NewLine;
            }
        }


        private void Encrypt_Click(object sender, RoutedEventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            // ===== 1. KIỂM TRA TÊN FILE LƯU =====
            string pathname = txtTenfile.Text.Trim();
            if (pathname.Length == 0)
            {
                MessageBox.Show("Nhập tên file để lưu");
                return;
            }
            pathname += ".enc";

            // ===== 2. KIỂM TRA KEY =====
            string k = txtKey.Text.Trim();
            if (k.Length != 16)
            {
                MessageBox.Show("Key phải có độ dài 16 byte!");
                return;
            }
            byte[] keyBytes = Encoding.UTF8.GetBytes(k); // 16byte

            // ===== 3. LẤY FILE + FOLDER TỪ txtPath =====
            string[] inputs = txtPath.Text
                .Split('\n')
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToArray();

            if (inputs.Length == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất 1 file hoặc folder!");
                return;
            }

            // ===== 4. THU THẬP TẤT CẢ FILE THỰC =====
            var collectedFiles = CollectFiles(inputs);

            if (collectedFiles.Count == 0)
            {
                MessageBox.Show("Không tìm thấy file hợp lệ!");
                return;
            }

            // ===== 5. XÁC ĐỊNH THƯ MỤC LƯU FILE .enc =====
            string basePath = inputs[0];
            string outDir = File.Exists(basePath)
                ? System.IO.Path.GetDirectoryName(basePath)
                : System.IO.Path.GetDirectoryName(basePath);

            

            // ===== 6. MERGE FILE =====
            byte[] merged = MergeFiles(collectedFiles);

            // ===== 7. NÉN =====
            byte[] compressed = aeszip.DeflateCompress(merged);

            // ===== 8. PADDING =====
            byte[] padded = aeszip.PKCS7Pad(compressed, 16);

            // ===== 9. SINH ROUND KEY =====
            byte[] roundKey = aeszip.KeyExpansion(keyBytes);

            // ===== 10. MÃ HÓA AES SONG SONG =====
            byte[] encrypted = new byte[padded.Length];
            int blockCount = padded.Length / 16;

            System.Threading.Tasks.Parallel.For(0, blockCount, i =>
            {
                byte[] block = new byte[16];
                Array.Copy(padded, i * 16, block, 0, 16);

                byte[] encBlock = aeszip.EncryptBlock(block, roundKey);
                Array.Copy(encBlock, 0, encrypted, i * 16, 16);          // (đại chi lay, vi tri bat dau lay, dịa chi lưu, vi tri bat dau lư, so luong lưu)
            });

            // ===== 11. GHI FILE =====
            string outFile = System.IO.Path.Combine(outDir, pathname);
            File.WriteAllBytes(outFile, encrypted);

            sw.Stop();

            MessageBox.Show(
                "Mã hóa xong!\n" +
                "File: " + outFile + "\n" +
                "Thời gian: " + sw.ElapsedMilliseconds + " ms"
            );

            // ===== 12. RESET UI =====
            txtPath.Text = "";
            txtTenfile.Text = "";
            txtKey.Text = "";
        }
        List<(string fullPath, string relativePath)> CollectFiles(string[] inputs)
        {
            var result = new List<(string, string)>();

            foreach (string input in inputs)
            {
                if (File.Exists(input))
                {
                    result.Add((input, System.IO.Path.GetFileName(input)));
                }
                else if (Directory.Exists(input))
                {
                    string rootName = System.IO.Path.GetFileName(input);

                    var files = Directory.GetFiles(
                        input,
                        "*.*",
                        SearchOption.AllDirectories
                    ); // lấy tất cả các path file trong thư mục chọn bất kể là thư mục con hay thư mục chắt

                    foreach (var f in files)
                    {
                        string rel = System.IO.Path.GetRelativePath(input, f);
                        string relPath = System.IO.Path.Combine(rootName, rel);
                        result.Add((f, relPath));
                    }
                }
            }
            return result;
        }


        private void Decryption_Click(object sender, RoutedEventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            // ===== 1. KIỂM TRA KEY =====
            string k = txtKey.Text.Trim();
            if (k.Length != 16)
            {
                MessageBox.Show("Key phải có độ dài 16 byte!");
                return;
            }
            byte[] keyBytes = Encoding.UTF8.GetBytes(k);

            // ===== 2. LẤY FILE .enc =====
            string encPath = txtPath.Text
                .Split('\n')
                .Select(x => x.Trim())
                .FirstOrDefault(x => File.Exists(x) && x.EndsWith(".enc"));

            if (string.IsNullOrEmpty(encPath))
            {
                MessageBox.Show("Hãy chọn file .enc hợp lệ!");
                return;
            }

            // ===== 3. SINH ROUND KEY =====
            byte[] roundKey = aeszip.KeyExpansion(keyBytes);

            // ===== 4. ĐỌC FILE MÃ HÓA =====
            byte[] encrypted = File.ReadAllBytes(encPath);

            if (encrypted.Length % 16 != 0)
            {
                MessageBox.Show("File mã hóa không hợp lệ!");
                return;
            }

            // ===== 5. GIẢI MÃ AES SONG SONG =====
            byte[] decrypted = new byte[encrypted.Length];
            int blockCount = encrypted.Length / 16;

            System.Threading.Tasks.Parallel.For(0, blockCount, i =>
            {
                byte[] block = new byte[16];
                Array.Copy(encrypted, i * 16, block, 0, 16);

                byte[] decBlock = aeszip.DecryptBlock(block, roundKey);
                Array.Copy(decBlock, 0, decrypted, i * 16, 16);
            });

            // ===== 6. UNPAD =====
            byte[] unpadded;
            try
            {
                unpadded = aeszip.PKCS7Unpad(decrypted, 16);
            }
            catch
            {
                MessageBox.Show("Key không đúng hoặc dữ liệu bị lỗi!");
                return;
            }

            // ===== 7. GIẢI NÉN =====
            byte[] merged;
            try
            {
                merged = aeszip.DeflateDecompress(unpadded);
            }
            catch
            {
                MessageBox.Show("Giải nén thất bại!");
                return;
            }

            // ===== 8. TẠO THƯ MỤC OUTPUT =====
            string baseDir = System.IO.Path.GetDirectoryName(encPath);
            string outDir = System.IO.Path.Combine(
                baseDir,
                System.IO.Path.GetFileNameWithoutExtension(encPath) + "_output"
            );

            Directory.CreateDirectory(outDir);

            // ===== 9. RESTORE FILE + FOLDER =====
            RestoreFiles(merged, outDir);

            sw.Stop();

            MessageBox.Show(
                "Giải mã xong!\n" +
                "Thư mục xuất: " + outDir + "\n" +
                "Thời gian: " + sw.ElapsedMilliseconds + " ms"
            );

            // ===== 10. RESET UI =====
            txtPath.Text = "";
            txtTenfile.Text = "";
            txtKey.Text = "";
        }


        public byte[] MergeFiles(List<(string fullPath, string relativePath)> files)
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                foreach (var f in files)
                {
                    byte[] pathBytes = Encoding.UTF8.GetBytes(f.relativePath);
                    byte[] dataBytes = File.ReadAllBytes(f.fullPath);

                    bw.Write(pathBytes.Length);
                    bw.Write(pathBytes);

                    bw.Write(dataBytes.Length);
                    bw.Write(dataBytes);
                }
                return ms.ToArray();
            }
        }


        public void RestoreFiles(byte[] merged, string outDir)
        {
            using (MemoryStream ms = new MemoryStream(merged))
            using (BinaryReader br = new BinaryReader(ms))
            {
                while (ms.Position < ms.Length)
                {
                    int pathLen = br.ReadInt32();
                    string relativePath = Encoding.UTF8.GetString(br.ReadBytes(pathLen));

                    int dataLen = br.ReadInt32();
                    byte[] data = br.ReadBytes(dataLen);

                    string fullPath = System.IO.Path.Combine(outDir, relativePath);                 // ghép thành thư mục VD: D:\Images\tên file.enc + _output\sub\dog.png outDir: D:\Images\tên file.enc + _output, relativePath: sub\dog.png
                    string dir = System.IO.Path.GetDirectoryName(fullPath);                         // lấy thư mục cha D:\Images\tên file.enc + _output\sub

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);                                             // nếu chưa tồn tại folder thì tạo, tạo toàn bộ cây thư mục

                    File.WriteAllBytes(fullPath, data);                                             // tạo file với data
                }
            }
        }


    }
}