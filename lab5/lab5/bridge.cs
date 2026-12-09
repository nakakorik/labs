using System;
using System.Collections.Generic;
using System.Text;

namespace lab5
{
    using System;

   
    public interface IDevice
    {
        bool IsEnabled { get; }
        int Level { get; set; } 
        void Enable();
        void Disable();
    }


    public class TV : IDevice
    {
        public bool IsEnabled { get; private set; }
        public int Level { get; set; } = 15;

        public void Enable()
        {
            IsEnabled = true;
            Console.WriteLine("Телевизор включён.");
        }

        public void Disable()
        {
            IsEnabled = false;
            Console.WriteLine("Телевизор выключен.");
        }
    }

   
    public class AC : IDevice
    {
        public bool IsEnabled { get; private set; }
        public int Level { get; set; } = 22;

        public void Enable()
        {
            IsEnabled = true;
            Console.WriteLine("Кондиционер запущен.");
        }

        public void Disable()
        {
            IsEnabled = false;
            Console.WriteLine("Кондиционер остановлен.");
        }
    }

    
    public abstract class RemoteControl
    {
        protected readonly IDevice Device;

        protected RemoteControl(IDevice device)
        {
            Device = device;
        }

        public void TogglePower()
        {
            if (Device.IsEnabled)
                Device.Disable();
            else
                Device.Enable();
        }

        public abstract void StepUp();
        public abstract void StepDown();
    }

    
    public class BasicRemote : RemoteControl
    {
        public BasicRemote(IDevice device) : base(device) { }

        public override void StepUp()
        {
            Device.Level += 1;
            Console.WriteLine($"[Обычный] {Device.Level}");
        }

        public override void StepDown()
        {
            Device.Level -= 1;
            Console.WriteLine($"[Обычный] {Device.Level}");
        }
    }

  
    public class ProRemote : RemoteControl
    {
        public ProRemote(IDevice device) : base(device) { }

        public override void StepUp()
        {
            Device.Level += 5;
            Console.WriteLine($"[Pro] {Device.Level}");
        }

        public override void StepDown()
        {
            Device.Level -= 5;
            Console.WriteLine($"[Pro]  {Device.Level}");
        }

        public void MuteOrReset()
        {
            Device.Level = 0;
            Console.WriteLine("[Pro] Значение сброшено в 0");
        }
    }


    internal class bridge
    {
    }
}
