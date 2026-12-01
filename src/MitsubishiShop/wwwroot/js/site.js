// Xác nhận trước khi thực hiện thao tác quan trọng (xóa, ẩn...)
// Dùng: <form data-xac-nhan="Nội dung câu hỏi"> ... </form>
document.addEventListener('submit', function (e) {
    var form = e.target;
    var cauHoi = form.getAttribute && form.getAttribute('data-xac-nhan');
    if (cauHoi && !window.confirm(cauHoi)) {
        e.preventDefault();
    }
});

// Xem trước ảnh trước khi tải lên (trang quản trị xe)
document.addEventListener('change', function (e) {
    var input = e.target;
    if (!input.matches || !input.matches('input[type=file][data-xem-truoc]')) {
        return;
    }
    var khung = document.getElementById(input.getAttribute('data-xem-truoc'));
    if (!khung) {
        return;
    }
    khung.innerHTML = '';
    Array.prototype.forEach.call(input.files, function (tep) {
        if (!tep.type.startsWith('image/')) {
            return;
        }
        var img = document.createElement('img');
        img.className = 'anh-nho me-2 mb-2';
        img.alt = tep.name;
        img.src = URL.createObjectURL(tep);
        khung.appendChild(img);
    });
});
