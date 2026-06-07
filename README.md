# AESZIP - Data Compression and Encryption Tool

## Overview

AESZIP là ứng dụng được xây dựng bằng C# và WPF nhằm kết hợp **nén dữ liệu bằng thuật toán DEFLATE** và **mã hóa dữ liệu bằng thuật toán AES-128** để bảo vệ và giảm kích thước dữ liệu trước khi lưu trữ hoặc truyền tải.

Quy trình xử lý dữ liệu:

1. Dữ liệu đầu vào được nén bằng thuật toán **DEFLATE**.
2. Dữ liệu sau khi nén được mã hóa bằng **AES-128**.
3. Kết quả được lưu thành một tệp có phần mở rộng **`.env`**.
4. Khi cần khôi phục dữ liệu:
   - Tệp `.env` được giải mã bằng AES.
   - Dữ liệu sau giải mã được giải nén bằng DEFLATE.
   - Dữ liệu ban đầu được phục hồi hoàn toàn.

---

## Features

- Nén dữ liệu bằng thuật toán DEFLATE.
- Mã hóa dữ liệu bằng AES-128.
- Tạo tệp đầu ra `.env` chứa dữ liệu đã nén và mã hóa.
- Giải mã và giải nén từ tệp `.env`.
- Khôi phục chính xác dữ liệu gốc.
- Giao diện người dùng trực quan bằng WPF.

---

## Technologies Used

- C#
- .NET Framework
- WPF (Windows Presentation Foundation)
- AES-128 Encryption
- DEFLATE Compression Algorithm

---

## Processing Workflow

### Compression & Encryption

```text
Original File
      │
      ▼
DEFLATE Compression
      │
      ▼
AES Encryption
      │
      ▼
Encrypted File (.env)
```

### Decryption & Decompression

```text
Encrypted File (.env)
      │
      ▼
AES Decryption
      │
      ▼
DEFLATE Decompression
      │
      ▼
Recovered Original File
```

---

## AES Implementation

Project tự cài đặt các thành phần chính của AES:

- Key Expansion
- SubBytes
- ShiftRows
- MixColumns
- AddRoundKey
- AES Encryption
- AES Decryption

Ngoài ra còn hỗ trợ:

- PKCS7 Padding
- PKCS7 Unpadding

---

## DEFLATE Compression

Thuật toán DEFLATE được sử dụng thông qua:

```csharp
System.IO.Compression.DeflateStream
```

Giúp:

- Giảm kích thước dữ liệu trước khi mã hóa.
- Tăng hiệu quả lưu trữ.
- Giảm dung lượng tệp đầu ra.

---

## File Format

### Input

- Text files
- Documents

### Output

```text
filename.env
```

Tệp `.env` chứa dữ liệu đã:

- Nén bằng DEFLATE
- Mã hóa bằng AES

---

## Result

Sau khi thực hiện:

```text
Compress + Encrypt
```

và tiếp tục:

```text
Decrypt + Decompress
```

hệ thống đảm bảo:

- Dữ liệu được phục hồi chính xác.
- Nội dung khôi phục giống hoàn toàn dữ liệu ban đầu.
- Không mất mát thông tin trong quá trình xử lý.

---

## Educational Purpose

Dự án được thực hiện nhằm:

- Tìm hiểu nguyên lý hoạt động của AES.
- Nghiên cứu kỹ thuật nén dữ liệu bằng DEFLATE.
- Kết hợp nén và mã hóa trong bảo vệ dữ liệu.
- Minh họa quy trình xử lý dữ liệu an toàn trong thực tế.

---
