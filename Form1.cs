using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PositionHex
{
    public partial class Form1 : Form
    {
        private IntPtr processHandle = IntPtr.Zero;
        private Process targetProcess = null;
        private bool isConnected = false;

        const int PROCESS_QUERY_INFORMATION = 0x0400;
        const int PROCESS_VM_READ = 0x0010;

        private System.Windows.Forms.Timer updateTimer = new System.Windows.Forms.Timer();
        // // Para detectar cambios
        private string lastHexValue = "";
        private string lastHexValue2 = "";


        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(
            int dwDesiredAccess,
            bool bInheritHandle,
            int dwProcessId
        );

        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr hObject);

        public Form1()
        {
            InitializeComponent();
            SetDisconnectedState();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                //
                // Intentar conectar a torrente.exe
                //

                Process[] processes = Process.GetProcessesByName("torrente");

                if (processes.Length == 0)
                {
                    SetDisconnectedState();
                    SetCleanup();
                    MessageBox.Show(
                        "Proceso torrente.exe no encontrado.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                targetProcess = processes[0];

                processHandle = OpenProcess(
                    PROCESS_QUERY_INFORMATION | PROCESS_VM_READ,
                    false,
                    targetProcess.Id
                );

                if (processHandle == IntPtr.Zero)
                {
                    SetDisconnectedState();
                    SetCleanup();
                    MessageBox.Show(
                        "No se pudo abrir el proceso.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Conectado
                isConnected = true;
                SetConnectedState();
            }
            else
            {
                // Desconectar
                if (processHandle != IntPtr.Zero)
                {
                    CloseHandle(processHandle);
                    processHandle = IntPtr.Zero;
                }
                targetProcess = null;
                isConnected = false;
                SetDisconnectedState();
                SetCleanup();
            }
        }

        private void SetCleanup()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        //
        // Importar ReadProcessMemory
        //

        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            int dwSize,
            out int lpNumberOfBytesRead
        );

        // Leer un puntero

        private IntPtr ReadPointer(IntPtr address)
        {
            byte[] buffer = new byte[IntPtr.Size];
            ReadProcessMemory(processHandle, address, buffer, buffer.Length, out _);

            if (IntPtr.Size == 4)
                return (IntPtr)BitConverter.ToInt32(buffer, 0);
            else
                return (IntPtr)BitConverter.ToInt64(buffer, 0);
        }

        // Resolver la cadena de punteros

        private IntPtr ResolvePointer()
        {
            // 1? Obtener base de vtKernel.dll
            ProcessModule vtKernel = null;

            foreach (ProcessModule module in targetProcess.Modules)
            {
                if (module.ModuleName.Equals("vtKernel.dll", StringComparison.OrdinalIgnoreCase))
                {
                    vtKernel = module;
                    break;
                }
            }

            if (vtKernel == null)
                return IntPtr.Zero;

            // 2? Dirección base + offset inicial
            IntPtr address = vtKernel.BaseAddress + 0x000C00D0;

            // 3? Offsets del pointer (los tuyos)
            int[] offsets =
            {
                0x14,
                0x54,
                0x00,
                0x5DC,
                0x190,
                0xA0,
                0x50
            };

            // 4? Resolver cadena
            foreach (int offset in offsets)
            {
                address = ReadPointer(address);
                address = (IntPtr)((int)address + offset);
            }

            return address;
        }

        //
        // Resolver la cadena de punteros 2
        private IntPtr ResolvePointer2()
        {
            // 1º Obtener base de vtKernel.dll
            ProcessModule vtKernel = null;

            foreach (ProcessModule module in targetProcess.Modules)
            {
                if (module.ModuleName.Equals("vtKernel.dll", StringComparison.OrdinalIgnoreCase))
                {
                    vtKernel = module;
                    break;
                }
            }

            if (vtKernel == null)
                return IntPtr.Zero;

            // 2º Dirección base + offset inicial
            IntPtr address = vtKernel.BaseAddress + 0x000BE998;

            // 3º Offsets del segundo pointer
            int[] offsets =
            {
                0xD4,
                0x14,
                0x254,
                0xB4,
                0x1C,
                0x20,
                0x8C4
    };

            // 4º Resolver cadena
            foreach (int offset in offsets)
            {
                address = ReadPointer(address);
                address = (IntPtr)((int)address + offset);
            }

            return address;
        }


        // Leer el valor final

        private string ReadHexValue(IntPtr address, int size = 12)
        {
            byte[] buffer = new byte[size];
            ReadProcessMemory(processHandle, address, buffer, size, out _);

            return BitConverter.ToString(buffer).Replace("-", "");
        }

        // Informacion si esta conectado o no
        private void SetConnectedState()
        {
            lblStatus.Text = "Estado: Activo";
            lblStatus.ForeColor = Color.Green;

            //
            // Mostramos el valor Hexadecimal
            IntPtr finalAddress = ResolvePointer();

            if (finalAddress != IntPtr.Zero)
            {
                txtHexOutput.Text = ReadHexValue(finalAddress, 12);
                lastHexValue = txtHexOutput.Text;
            }
            else
            {
                txtHexOutput.Text = "Pointer no válido";
                lastHexValue = "";
            }

            //
            // Mostramos el valor Hexadecimal (Puntero 2)
            IntPtr finalAddress2 = ResolvePointer2();

            if (finalAddress2 != IntPtr.Zero)
            {
                txtHexOutput2.Text = ReadHexValue(finalAddress, 12) + ReadHexValue(finalAddress2, 4);
                lastHexValue2 = txtHexOutput2.Text;
            }
            else
            {
                txtHexOutput2.Text = "Pointer no válido";
                lastHexValue2 = "";
            }


            // Configurar el timer para actualizar valores automáticamente
            updateTimer.Interval = 1000; // 1000 ms
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();

            btnConnect.Text = "Desconectar";
        }

        private void SetDisconnectedState()
        {
            lblStatus.Text = "Estado: Desactivado";
            lblStatus.ForeColor = Color.Red;
            txtHexOutput.Clear();
            txtHexOutput2.Clear();

            // Detener el timer al desconectar
            updateTimer.Stop();
            lastHexValue = "";
            lastHexValue2 = "";

            btnConnect.Text = "Conectar";
        }

        // Evento del timer para actualizar valores
        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            // Si el proceso ya no existe, desconectar
            if (targetProcess == null || targetProcess.HasExited)
            {
                if (processHandle != IntPtr.Zero)
                {
                    CloseHandle(processHandle);
                    processHandle = IntPtr.Zero;
                }

                targetProcess = null;
                isConnected = false;

                SetDisconnectedState();
                return;
            }

            if (processHandle == IntPtr.Zero)
                return;

            //
            // Pointer 1
            //

            IntPtr finalAddress = ResolvePointer();

            if (finalAddress != IntPtr.Zero)
            {
                string currentHex = ReadHexValue(finalAddress, 12);

                // Actualizar solo si cambió
                if (currentHex != lastHexValue)
                {
                    txtHexOutput.Text = currentHex;
                    lastHexValue = currentHex;
                }
            }
            else
            {
                txtHexOutput.Text = "Pointer no válido";
            }

            //
            // Pointer 2
            //

            IntPtr finalAddress2 = ResolvePointer2();

            if (finalAddress2 != IntPtr.Zero)
            {
                string currentHex2 = ReadHexValue(finalAddress, 12) + ReadHexValue(finalAddress2, 4);

                // Actualizar solo si cambió
                if (currentHex2 != lastHexValue2)
                {
                    txtHexOutput2.Text = currentHex2;
                    lastHexValue2 = currentHex2;
                }
            }
            else
            {
                txtHexOutput2.Text = "Pointer no válido";
            }

        }



        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
