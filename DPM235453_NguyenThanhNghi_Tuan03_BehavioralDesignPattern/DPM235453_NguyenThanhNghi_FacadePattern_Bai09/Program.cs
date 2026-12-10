using System;

namespace DPM235453_NguyenThanhNghi_FacadePattern_Bai09
{
    // 1. Subsystem Classes (Các hệ thống con phức tạp)
    public class DVDPlayer
    {
        public void On() => Console.WriteLine("DVD Player: Da bat.");
        public void Play(string movie) => Console.WriteLine($"DVD Player: Dang phat phim '{movie}'.");
        public void Off() => Console.WriteLine("DVD Player: Da tat.");
    }

    public class Projector
    {
        public void On() => Console.WriteLine("Projector: Da bat may chieu.");
        public void SetWideScreen() => Console.WriteLine("Projector: Chuyen che do khung hinh 16:9.");
        public void Off() => Console.WriteLine("Projector: Da tat may chieu.");
    }

    public class AudioAmplifier
    {
        public void On() => Console.WriteLine("Amplifier: Da bat am ly.");
        public void SetVolume(int level) => Console.WriteLine($"Amplifier: Am luong thiet lap muc {level}.");
        public void Off() => Console.WriteLine("Amplifier: Da tat am ly.");
    }

    public class TheaterLights
    {
        public void Dim(int level) => Console.WriteLine($"Theater Lights: Den phong giam do sang xuong {level}%.");
        public void On() => Console.WriteLine("Theater Lights: Bat sang den phong.");
    }

    // 2. Facade: Cung cấp giao diện đơn giản để điều khiển toàn bộ Subsystem
    public class HomeTheaterFacade
    {
        private readonly DVDPlayer _dvd;
        private readonly Projector _projector;
        private readonly AudioAmplifier _amp;
        private readonly TheaterLights _lights;

        public HomeTheaterFacade(DVDPlayer dvd, Projector projector, AudioAmplifier amp, TheaterLights lights)
        {
            _dvd = dvd;
            _projector = projector;
            _amp = amp;
            _lights = lights;
        }

        public void WatchMovie(string movie)
        {
            Console.WriteLine($"=== CHUAN BI XEM PHIM: {movie} ===");
            _lights.Dim(10);
            _projector.On();
            _projector.SetWideScreen();
            _amp.On();
            _amp.SetVolume(50);
            _dvd.On();
            _dvd.Play(movie);
            Console.WriteLine("-> Xem phim vui ve!\n");
        }

        public void EndMovie()
        {
            Console.WriteLine("=== TAT HE THONG RAP CHIEU PHIM ===");
            _dvd.Off();
            _amp.Off();
            _projector.Off();
            _lights.On();
            Console.WriteLine("-> Da tat toan bo thiet bi.");
        }
    }

    // 3. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Facade Pattern Bai 09";
            Console.WriteLine("==================================================");
            Console.WriteLine("        THUC HANH FACADE PATTERN - BAI 09         ");
            Console.WriteLine("==================================================\n");

            // Khởi tạo các Subsystem
            DVDPlayer dvd = new DVDPlayer();
            Projector projector = new Projector();
            AudioAmplifier amp = new AudioAmplifier();
            TheaterLights lights = new TheaterLights();

            // Khởi tạo Facade
            HomeTheaterFacade homeTheater = new HomeTheaterFacade(dvd, projector, amp, lights);

            // Client chỉ gọi 1 phương thức đơn giản
            homeTheater.WatchMovie("Avengers: Endgame");

            Console.WriteLine("Nhan pham bat ky de ket thuc phim...");
            Console.ReadKey();
            Console.WriteLine();

            homeTheater.EndMovie();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de thoat...");
            Console.ReadKey();
        }
    }
}