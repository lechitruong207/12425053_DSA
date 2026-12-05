using System;

class Node
{
    public int Data;
    public Node Left, Right;

    public Node(int data)
    {
        Data = data;
        Left = Right = null;
    }
}

class CayNhiPhan
{
    // Bài 1: Đếm số nút
    static int DemNut(Node root)
    {
        if (root == null) return 0;
        return 1 + DemNut(root.Left) + DemNut(root.Right);
    }

    // Bài 2: Tính tổng giá trị các nút
    static int TongGiaTri(Node root)
    {
        if (root == null) return 0;
        return root.Data + TongGiaTri(root.Left) + TongGiaTri(root.Right);
    }

    // Bài 3: Hiển thị giá trị các nút (duyệt NLR)
    static void HienThi(Node root)
    {
        if (root == null) return;
        Console.Write(root.Data + " ");
        HienThi(root.Left);
        HienThi(root.Right);
    }

    // Bài 4: Hiển thị các nút có giá trị chẵn
    static void HienThiChan(Node root)
    {
        if (root == null) return;
        if (root.Data % 2 == 0)
            Console.Write(root.Data + " ");
        HienThiChan(root.Left);
        HienThiChan(root.Right);
    }

    // Bài 5: Đếm các nút có giá trị chẵn
    static int DemChan(Node root)
    {
        if (root == null) return 0;
        int dem = (root.Data % 2 == 0) ? 1 : 0;
        return dem + DemChan(root.Left) + DemChan(root.Right);
    }

    // Bài 6: Đếm số con của một nút (0, 1 hoặc 2)
    static int DemCon(Node node)
    {
        if (node == null) return 0;
        int dem = 0;
        if (node.Left != null) dem++;
        if (node.Right != null) dem++;
        return dem;
    }

    // Bài 7: Hiển thị các nút trên cây con trái của cây
    static void HienThiCayConTrai(Node root)
    {
        if (root == null || root.Left == null) return;
        HienThi(root.Left);
    }

    // Bài 8: Duyệt cây theo các thứ tự
    static void NLR(Node root) // Tiền thứ tự
    {
        if (root == null) return;
        Console.Write(root.Data + " ");
        NLR(root.Left);
        NLR(root.Right);
    }

    static void LNR(Node root) // Trung thứ tự
    {
        if (root == null) return;
        LNR(root.Left);
        Console.Write(root.Data + " ");
        LNR(root.Right);
    }

    static void LRN(Node root) // Hậu thứ tự
    {
        if (root == null) return;
        LRN(root.Left);
        LRN(root.Right);
        Console.Write(root.Data + " ");
    }

    static void Main()
    {
        // Tạo cây mẫu:
        //          10
        //         /  \
        //        4    7
        //       / \    \
        //      2   5    8
        Node root = new Node(10);
        root.Left = new Node(4);
        root.Right = new Node(7);
        root.Left.Left = new Node(2);
        root.Left.Right = new Node(5);
        root.Right.Right = new Node(8);

        Console.WriteLine("Bai 1 - So nut: " + DemNut(root));
        Console.WriteLine("Bai 2 - Tong gia tri: " + TongGiaTri(root));

        Console.Write("Bai 3 - Hien thi cac nut: ");
        HienThi(root);

        Console.Write("\nBai 4 - Cac nut chan: ");
        HienThiChan(root);

        Console.WriteLine("\nBai 5 - So nut chan: " + DemChan(root));
        Console.WriteLine("Bai 6 - So con cua nut goc: " + DemCon(root));

        Console.Write("Bai 7 - Cac nut cay con trai: ");
        HienThiCayConTrai(root);

        Console.Write("\nBai 8 - NLR: ");
        NLR(root);
        Console.Write("\n        LNR: ");
        LNR(root);
        Console.Write("\n        LRN: ");
        LRN(root);
        Console.WriteLine();
    }
}