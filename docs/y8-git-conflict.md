# Thực hành Git nâng cao: Mô phỏng & giải quyết Merge Conflict — Y8

## 1. Mục tiêu
- Tạo xung đột hợp nhất (merge conflict) thực tế giữa 2 nhánh `docs/conflict-a` và `docs/conflict-b` cùng sửa một dòng trong tài liệu.
- Xử lý conflict thủ công sạch sẽ, giữ nguyên logic/nội dung cần thiết của cả 2 nhánh và giữ `main` ở trạng thái build & test XANH.

## 2. Kết quả sau khi giải quyết conflict (hợp nhất cả 2 nhánh)
Ghi chu phien ban: Cap nhat cau hinh Timeout=30s, Chrome Headless (Nhanh A) va chay song song LevelOfParallelism=3 (Nhanh B)

## 3. Mô phỏng xung đột đã thực hiện
1. Tạo 2 nhánh `docs/conflict-a` (`29ef0ab`) và `docs/conflict-b` (`4588bfc`) từ cùng commit nền `69a9ff3` trên `main`.
2. Nhánh `docs/conflict-a` sửa dòng mục tiêu thành cấu hình Timeout/Chrome Headless; nhánh `docs/conflict-b` sửa cùng dòng đó thành cấu hình chạy song song `LevelOfParallelism=3`.
3. Hợp nhất `docs/conflict-a` vào `main` trước, sau đó chạy `git merge docs/conflict-b` → Git báo xung đột thực tế:
   ```text
   Auto-merging docs/y8-git-conflict.md
   CONFLICT (content): Merge conflict in docs/y8-git-conflict.md
   Automatic merge failed; fix conflicts and then commit the result.
   ```
4. Nội dung conflict markers xuất hiện trong file:
   ```text
   <<<<<<< HEAD
   Ghi chu phien ban: Cap nhat cau hinh Timeout=30s va Chrome Headless (Nhanh A)
   =======
   Ghi chu phien ban: Bo sung cau hinh song song LevelOfParallelism=3 (Nhanh B)
   >>>>>>> docs/conflict-b
   ```

## 4. Cách xử lý
- Mở file bị xung đột, đối chiếu nội dung giữa khối `<<<<<<< HEAD` (từ `docs/conflict-a`) và khối `>>>>>>> docs/conflict-b`.
- Hợp nhất đầy đủ thông tin cấu hình của cả hai nhánh vào một dòng thống nhất, xóa toàn bộ ký tự đánh dấu conflict (`<<<<<<<`, `=======`, `>>>>>>>`).
- Chạy lại `dotnet build` & `dotnet test` để chắc chắn nhánh `main` vẫn ở trạng thái XANH trước khi `git add` và `git commit`.
