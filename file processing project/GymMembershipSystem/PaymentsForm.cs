using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace GymMembershipSystem
{
    public partial class PaymentsForm : Form
    {
        FileStream fs;
        StreamReader sr;
        StreamWriter sw;
        string fileName = "Payments.txt";

        public PaymentsForm()
        {
            InitializeComponent();
            fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            sr = new StreamReader(fs);
            sw = new StreamWriter(fs);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
           
        }

        private void AddPayment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MemberName.Text) ||
               string.IsNullOrEmpty(Amount.Text) ||
               string.IsNullOrEmpty(Date.Text))

            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            fs.Seek(0, SeekOrigin.End);

            string record =
                MemberName.Text + "/" +
                Amount.Text + "/" +
                Date.Text + "/";


            sw.WriteLine(record);
            sw.Flush();

            MessageBox.Show("Payment Added Successfully!");

            MemberName.Clear();
            Amount.Clear();
            Date.Clear();
        }
        private void DisplayPayments_Click(object sender, EventArgs e)
        {
            fs.Seek(0, SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string line;
            string allPayments = "";

            while ((line = sr.ReadLine()) != null)
            {
                if (string.IsNullOrEmpty(line)) continue;

                string[] f = line.Split('/');

                if (f.Length < 4) continue;

                allPayments +=
                    "Name: " + f[0] + "\n" +
                    "Amount: " + f[1] + "\n" +
                    "Date: " + f[2] + "\n" +
                    "Type: " + f[3] + "\n" +
                    "------------------------\n";
            }

            if (allPayments == "")
                MessageBox.Show("No payments found");
            else
                MessageBox.Show(allPayments);
        }

        private void SearchPayment_Click(object sender, EventArgs e)
        {
            fs.Seek(0, SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string key = MemberName.Text;
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] f = line.Split(',');

                if (f.Length < 4) continue;

                if (f[0] == key)
                {
                    Amount.Text = f[1];
                    Date.Text = f[2];
                    MessageBox.Show("Payment Found!");
                   
                }
                else
                { MessageBox.Show("Payment Not Found!");}
            }
        }

        private void DeletePayment_Click(object sender, EventArgs e)
        {
            fs.Seek(0, SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string key = MemberName.Text;
            string line;
            string tempFile = "TempPayments.txt";

            using (StreamWriter writer = new StreamWriter(tempFile))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] f = line.Split(',');

                    if (f.Length < 4) continue;

                    if (f[0] == key) continue; 

                    writer.WriteLine(line);
                }
            }

            File.Delete(fileName);
            File.Move(tempFile, fileName);

            MessageBox.Show("Payment Deleted if existed.");
        }
    }
}
    

