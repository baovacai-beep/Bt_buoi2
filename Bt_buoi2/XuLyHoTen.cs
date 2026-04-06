using System;

namespace Bt_buoi2
{
    public class XuLyHoTen
    {
        // Thuộc tính lưu trữ họ tên
        public string HoTen { get; set; }

        // Constructor
        public XuLyHoTen(string hoTenInput)
        {
            this.HoTen = hoTenInput.Trim(); // Cắt khoảng trắng 2 đầu
        }

        // Hàm hỗ trợ: Cắt chuỗi thành mảng các từ
        private string[] LayMangCacTu()
        {
            if (string.IsNullOrWhiteSpace(HoTen)) return new string[0];
            return HoTen.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        // Chức năng 1: In lời giới thiệu
        public string InLoiGioiThieu()
        {
            if (string.IsNullOrWhiteSpace(HoTen)) return "Vui lòng nhập họ tên!";
            return $"Chào mừng đến với chương trình xử lý họ tên của {HoTen}";
        }

        // Chức năng 2: Lấy Họ Lót
        public string LayHoLot()
        {
            string[] words = LayMangCacTu();
            if (words.Length <= 1) return "Không có họ lót";
            return string.Join(" ", words, 0, words.Length - 1);
        }

        // Chức năng 3: Lấy Tên
        public string LayTen()
        {
            string[] words = LayMangCacTu();
            if (words.Length == 0) return "";
            return words[words.Length - 1];
        }

        // Chức năng 4: Đếm từ
        public int DemTu()
        {
            return LayMangCacTu().Length;
        }

        // Chức năng 5: Hoa đầu từ
        public string HoaDauTu()
        {
            string[] words = LayMangCacTu();
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
                }
            }
            return string.Join(" ", words);
        }
    }
}