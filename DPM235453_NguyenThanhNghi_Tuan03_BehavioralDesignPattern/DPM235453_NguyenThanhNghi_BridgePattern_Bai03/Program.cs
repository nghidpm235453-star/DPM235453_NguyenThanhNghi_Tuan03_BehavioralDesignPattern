using System;

namespace DPM235453_NguyenThanhNghi_BridgePattern_Bai03
{
    // 1. Implementation Interface: Định nghĩa giao diện cho các thiết bị
    public interface IDevice
    {
        bool IsEnabled();
        void Enable();
        void Disable();
        int GetVolume();
        void SetVolume(int percent);
    }

    // 2. Concrete Implementations: Các thiết bị cụ thể
    public class TvDevice : IDevice
    {
        private bool _on = false;
        private int _volume = 30;

        public bool IsEnabled() => _on;
        public void Enable() { _on = true; Console.WriteLine("TV: Da bat nguon."); }
        public void Disable() { _on = false; Console.WriteLine("TV: Da tat nguon."); }
        public int GetVolume() => _volume;
        public void SetVolume(int percent)
        {
            _volume = percent;
            Console.WriteLine($"TV: Am luong hien tai la {_volume}%.");
        }
    }

    public class RadioDevice : IDevice
    {
        private bool _on = false;
        private int _volume = 15;

        public bool IsEnabled() => _on;
        public void Enable() { _on = true; Console.WriteLine("Radio: Da bat nguon."); }
        public void Disable() { _on = false; Console.WriteLine("Radio: Da tat nguon."); }
        public int GetVolume() => _volume;
        public void SetVolume(int percent)
        {
            _volume = percent;
            Console.WriteLine($"Radio: Am luong hien tai la {_volume}%.");
        }
    }

    // 3. Abstraction: Lớp điều khiển chứa tham chiếu tới IDevice (Cầu nối Bridge)
    public class RemoteControl
    {
        protected IDevice _device;

        public RemoteControl(IDevice device)
        {
            _device = device;
        }

        public void TogglePower()
        {
            if (_device.IsEnabled())
                _device.Disable();
            else
                _device.Enable();
        }

        public void VolumeUp()
        {
            _device.SetVolume(_device.GetVolume() + 10);
        }

        public void VolumeDown()
        {
            _device.SetVolume(_device.GetVolume() - 10);
        }
    }

    // 4. Refined Abstraction: Lớp điều khiển nâng cao bổ sung tính năng
    public class AdvancedRemoteControl : RemoteControl
    {
        public AdvancedRemoteControl(IDevice device) : base(device) { }

        public void Mute()
        {
            Console.WriteLine("Advanced Remote: Kich hoat che do Im lang (Mute).");
            _device.SetVolume(0);
        }
    }

    // 5. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Bridge Pattern Bai 03";
            Console.WriteLine("==================================================");
            Console.WriteLine("        THUC HANH BRIDGE PATTERN - BAI 03         ");
            Console.WriteLine("==================================================\n");

            // Điều khiển TV bằng Remote thường
            Console.WriteLine("--- Dieut khien TV bang Remote Thuong ---");
            IDevice tv = new TvDevice();
            RemoteControl remote = new RemoteControl(tv);
            remote.TogglePower();
            remote.VolumeUp();

            Console.WriteLine("\n--- Dieu khien Radio bang Remote Nâng cao ---");
            IDevice radio = new RadioDevice();
            AdvancedRemoteControl advancedRemote = new AdvancedRemoteControl(radio);
            advancedRemote.TogglePower();
            advancedRemote.VolumeUp();
            advancedRemote.Mute();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}