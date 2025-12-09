using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GymMembershipSystem
{
    public partial class MembersForm : Form
    {
        string fileName = "Members.txt";
        FileStream fs;
        StreamReader sr;
        StreamWriter sw;
        public MembersForm()
        {
            InitializeComponent();
            fs = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite);
            sr = new StreamReader(fs);
            sw = new StreamWriter(fs);
        }
        private void MembersForm_Load(object sender, EventArgs e)
        {
        
        }
        private void Add_Click(object sender, EventArgs e)
        {

           if (string.IsNullOrEmpty(MemberName.Text));
               string.IsNullOrEmpty(MemberAge.Text);
               string.IsNullOrEmpty(MemberPhone.Text);
               string.IsNullOrEmpty(MembershipType.Text);
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            fs.Seek(0, SeekOrigin.End);

            string record =
                MemberName.Text + "/" +
                MemberAge.Text + "/" +
                MemberPhone.Text + "/" +
                MembershipType.Text;

            sw.WriteLine(record); 
            sw.Flush();

            MessageBox.Show("Member Added Successfully!");
            MemberName.Clear();
            MemberAge.Clear();
            MemberPhone.Clear();
            MembershipType.Clear();
        }

        private void Display_Click(object sender, EventArgs e)
        {
            fs.Seek(0, SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string line;
            string allMembers= "";

            while ((line = sr.ReadLine()) != null)
            {
                if (line.Length == 0 || line[0] == '*')
                    continue;

                string[] f = line.Split('/');

              allMembers +=
                 "Name: " + f[0] + "\n" +
                 "Age: " + f[1] + "\n" +
                 "Phone: " + f[2] + "\n" +
                 "Membership: " + f[3] + "\n" +
                 "-------------------------\n";
            }

            if (allMembers == "")
                MessageBox.Show("No members found");
            else
                MessageBox.Show(allMembers);
        }
        private void Search_Click(object sender, EventArgs e)
        {
            fs.Seek(0,SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string key = MemberName.Text;
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                if (line.Length == 0 || line[0] == '*')
                    continue;

                string[] f = line.Split('/');

                if (f[0] == key)
                {
                    MemberAge.Text = f[1];
                    MemberPhone.Text = f[2];
                    MembershipType.Text = f[3];
                    MessageBox.Show("Member Found!");
                    return;
                }
                else
                {
                    MessageBox.Show("Member Not Found!");
                }
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            fs.Seek(0,SeekOrigin.Begin);
            sr.DiscardBufferedData();

            string key = MemberName.Text;
            string line;
            int count = 0;

            while ((line = sr.ReadLine()) != null)
            {
                if (line.Length == 0)
                {
                    count += 2; 
                    continue;
                }

                string[] f = line.Split('/');

                if (line[0] != '*' && f.Length >= 1 && f[0] == key)
                {
                    fs.Seek(count, SeekOrigin.Begin);
                    sw.Write("*");
                    sw.Flush();
                    fs.Flush();

                    MessageBox.Show("Member Deleted!");
                    return;
                }

                count += line.Length + 2;
            }

            MessageBox.Show("Member Not Found!");
        }
    }
}
        
