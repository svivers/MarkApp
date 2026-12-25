using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using MarkApp.Common.FluentParsing;
using MarkApp.Common.FluentParsing.Splits;

namespace MarkApp.Services.Camera
{
    public class HikrobotCameraReader : ICameraReadService
    {
        public const int DEFAULT_BUFFER_SIZE = 1024;

        private readonly byte[] m_buffer;
        private readonly string m_noRead;
        private readonly StrictParser<int, char> m_parser;
        private TcpClient? m_client;
        private Action<bool>? CurrentConnectionCallback;

        public HikrobotCameraReader(string prefix, string postfix, string noRead, int bufferSize = DEFAULT_BUFFER_SIZE)
        {
            if (bufferSize < 0)
                throw new ArgumentOutOfRangeException(nameof(bufferSize));

            m_noRead = noRead;
            m_buffer = new byte[bufferSize];

            ISplit<int, char> split = new BetweenSplit<int, char>(0, prefix.AsMemory(), postfix.AsMemory());
            split = new TrimSplit<int, char>(split, prefix.Length, postfix.Length);
            m_parser = StrictParser<int, char>.Create().Add(split).Build();
        }

        public event Action<string> OnRead;
        public event Action OnNoRead;

        public void Connect(IPAddress ip, int port, Action<bool> ConnectionResult)
        {
            if (CurrentConnectionCallback != null)
                throw new InvalidOperationException("Currently connecting");

            if (m_client != null && m_client.Connected)
                throw new InvalidOperationException("Already connected");

            CurrentConnectionCallback = ConnectionResult;
            m_client = new TcpClient();
            m_client.BeginConnect(ip, port, HandleConnectionResult, null);
        }

        public void Close()
        {
            m_client?.Close();
        }

        private void ProcessRead(byte[] bytes, int count)
        {
            string read = Encoding.UTF8.GetString(bytes, 0, count);

            if (!m_parser.TryParse(read.AsMemory(), out FieldAccessor<int, char> accessor))
                return;

            if (accessor[0].IsEmpty)
                return;

            read = accessor[0].Value.ToString();

            if (read == m_noRead)
            {
                OnNoRead?.Invoke();
                return;
            }

            OnRead?.Invoke(read);
        }

        private void HandleConnectionResult(IAsyncResult result)
        {
            CurrentConnectionCallback?.Invoke(m_client.Connected);
            CurrentConnectionCallback = null;

            if (m_client.Connected)
                StartRead();
        }

        private void StartRead()
        {
            m_client.GetStream().BeginRead(m_buffer, 0, m_buffer.Length, HandleRead, null);
        }

        private void HandleRead(IAsyncResult result)
        {
            int bytesRead = m_client.GetStream().EndRead(result);
            ProcessRead(m_buffer, bytesRead);
            StartRead();
        }
    }
}
