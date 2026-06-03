List<Stand> daftarStand = new List<Stand>()
{
        new StandOutdoor("Outdoor-1", 400000),
        new StandOutdoor("Outdoor-2", 500000),
        new StandIndoor("Indoor-1",   700000),
        new StandIndoor("Indoor-2",   800000),
        new StandPremium("Premium-1", 1800000),
        new StandPremium("Premium-2", 2000000),
};

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Moklet Expo Management Center ===");
    Console.WriteLine("\nDaftar Stand Tersedia");

    foreach (var stand in daftarStand)
    {
        stand.DisplayInfo();
    }
    Console.WriteLine("\nPilih Menu");
    Console.WriteLine("1. Sewa Stand \n2. Akhiri Sewa Stand \n3. Keluar");
    Console.Write("Pilihan: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Masukan nama stand: ");
        string stand_sewa = Console.ReadLine();

        var cari_stand = daftarStand.FirstOrDefault(ck => string.Equals(stand_sewa, ck.namaStand, StringComparison.OrdinalIgnoreCase));

        if (cari_stand == null)
        {
            Console.WriteLine($"Stand dengan nama {stand_sewa} tidak ditemukan ");
        }
        else if (cari_stand.IsAvailable)
        {
            Console.Write("\nMasukan Jumlah Hari: ");
            int hari = int.Parse(Console.ReadLine());

            double total_sewa = cari_stand.HitungTotal(hari);
            Console.WriteLine($"Total Biaya: Rp {total_sewa}");
            Console.WriteLine($"\n{stand_sewa} berhasil disewakan selama {hari}");

            cari_stand.UbahStatus();
        }
        else
        {
            Console.WriteLine($"\nStand {stand_sewa} sedang tidak tersedia");
        }
    }
    else if (pilihan == "2")
    {
        Console.WriteLine("\nDaftar stand yang Sedang Disewakan:");
        foreach (var i in daftarStand)
        {
            if (!i.IsAvailable)
            {
                i.DisplayInfo();
            }
        }

        Console.Write("\nMasukan nama stand yang ingin dikembalikan: ");
        string stand_sewa = Console.ReadLine();

        var cari_stand = daftarStand.FirstOrDefault(ck => string.Equals(stand_sewa, ck.namaStand, StringComparison.OrdinalIgnoreCase));

        if (cari_stand == null)
        {
            Console.WriteLine($"\nStand dengan nama {stand_sewa} tidak ditemukan");
        }
        else if (!cari_stand.IsAvailable)
        {
            cari_stand.UbahStatus();
            Console.WriteLine($"\nSewa stand {cari_stand.namaStand} berhasil diakhiri");
        }
        else
        {
            Console.WriteLine($"\nStand {stand_sewa} belum disewa");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTerimakasih....");
        Console.WriteLine("\nTekan ENTER.....");
        Console.ReadLine();
        break;
    }

    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }

    Console.WriteLine("\nTekan ENTER untuk mengulang");
    Console.ReadLine();
}
class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _isAvailable;

    public Stand(string namaStand, double hargaSewaPerHari)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _isAvailable = true;
    }

    public string namaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nama Stand tidak boleh kosong atau hanya berisi spasi.");
            }

            namaStand = value;
        }
    }
    public double hargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }

        set
        {
            if (value < 0)
            {
                Console.WriteLine("Harga sewa tidak bisa negatif");
            }
            else
            {
                _hargaSewaPerHari = value;
            }
        }
    }
    public bool IsAvailable
    {
        get { return _isAvailable; }
    }

    public void DisplayInfo()
    {
        string status = IsAvailable ? "Tersedia" : "Tidak Tersedia";
        Console.WriteLine($"{namaStand,-12} | Rp {_hargaSewaPerHari,-7} / hari | {status}");

    }

    public void UbahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return hargaSewaPerHari * jumlahHari;
    }
}

class StandOutdoor : Stand
{
    protected double _biayaTenda = 7500;

    public StandOutdoor(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {

    }

    public double biayaTenda
    {
        get { return _biayaTenda; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return (hargaSewaPerHari * jumlahHari) + (biayaTenda * jumlahHari);
    }
}
class StandIndoor : Stand
{
    protected double _biayaListrik = 100000;

    public StandIndoor(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari) { }

    public double BiayaListrik
    {
        get { return _biayaListrik; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return (_hargaSewaPerHari * jumlahHari) + (_biayaListrik * jumlahHari);
    }
}


class StandPremium : Stand
{
    protected double _biayaKeamanan = 300000;

    public StandPremium(string namaStand, double hargaSewaPerHari)
        : base(namaStand, hargaSewaPerHari) { }

    public double BiayaKeamanan
    {
        get { return _biayaKeamanan; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return (_hargaSewaPerHari * jumlahHari) + _biayaKeamanan;
    }
}

