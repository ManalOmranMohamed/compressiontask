using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream ns;
        BinaryReader br;
        BinaryWriter bw;

        string selectedFile = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFile = ofd.FileName;

                textBox1.Text = selectedFile;
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {

                byte[] fileBytes = File.ReadAllBytes(selectedFile);

                bw.Write(fileBytes.Length);               
                bw.Write(fileBytes);

                label1.Text = "File Sent";
                int compressedSize = br.ReadInt32();
               
                byte[] compressedBytes = br.ReadBytes(compressedSize);
                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "GZip File|*.gz";
                sfd.FileName = "compressed.gz";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, compressedBytes);

                    label1.Text = "Compressed File Saved Successfully";
                }

                label1.Text = "Compressed File Received";

                ns.Close();
                client.Close();
            }
            catch (Exception ex)
            {
                label1.Text = ex.Message;
            }

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();

                client.Connect("127.0.0.1", 5000);

                ns = client.GetStream();

                br = new BinaryReader(ns);

                bw = new BinaryWriter(ns);
                label1.Text = "Connected To Server";
            }
            catch (Exception ex)
            {
                label1.Text = ex.Message;
            }
        }
    }
}
