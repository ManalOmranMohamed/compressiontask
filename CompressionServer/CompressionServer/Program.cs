using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);

        server.Start();

        Console.WriteLine("Server Started...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();

            Console.WriteLine("Client Connected");

            Thread t = new Thread(() => HandleClient(client));

            t.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        try
        {
            NetworkStream ns = client.GetStream();

            BinaryReader br = new BinaryReader(ns);
            BinaryWriter bw = new BinaryWriter(ns);

            int fileSize = br.ReadInt32();
            byte[] fileBytes = br.ReadBytes(fileSize);

            File.WriteAllBytes("received.txt", fileBytes);

            Console.WriteLine("File Received");
            byte[] compressedBytes;

            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(ms, CompressionMode.Compress))
                {
                    gzip.Write(fileBytes, 0, fileBytes.Length);
                }

                compressedBytes = ms.ToArray();
            }

            Console.WriteLine("Compression Done");
            bw.Write(compressedBytes.Length);    
            bw.Write(compressedBytes);
            Console.WriteLine("Compressed File Sent");
            ns.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}