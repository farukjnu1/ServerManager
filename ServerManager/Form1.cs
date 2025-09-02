using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerManager
{
    public partial class Form1 : Form
    {
        string conStr = "Server=localhost;Database=GPSDB;User ID=sa;Password=123";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDropUnauthTbl_Click(object sender, EventArgs e)
        {
            SqlConnection con;
            SqlCommand cmd;
            SqlDataReader rd;

            // get all track tables
            con = new SqlConnection(conStr);
            cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            cmd.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME LIKE 'Track_%'";
            rd = cmd.ExecuteReader();
            List<string> strTEIDs = new List<string>();
            while (rd.Read())
            {
                string TABLE_NAME = rd.GetString(0);
                if (TABLE_NAME.Contains("__"))
                {
                    TABLE_NAME = "-" + TABLE_NAME.Substring(7, TABLE_NAME.Length - 7);
                    strTEIDs.Add(TABLE_NAME);
                }
                else
                {
                    TABLE_NAME = TABLE_NAME.Substring(6, TABLE_NAME.Length - 6);
                    strTEIDs.Add(TABLE_NAME);
                }
            }
            rd.Close();
            cmd.Dispose();
            con.Close();

            // take garbage table
            List<string> garbageTables = new List<string>();
            var gars = new List<string>();
            foreach (string strTEID in strTEIDs)
            {
                //con = new SqlConnection(conStr);
                //cmd = new SqlCommand();
                //cmd.Connection = con;
                //con.Open();
                //cmd.CommandText = "SELECT nID FROM Table_Car WHERE strTEID = '" + strTEID + "'";
                //rd = cmd.ExecuteReader();
                //rd.Read();
                //if (!rd.HasRows)
                //{
                //    string garbageTable = strTEID;
                //    if (garbageTable.Contains("-"))
                //    {
                //        garbageTable = "Track__" + garbageTable.Substring(1, garbageTable.Length - 1);
                //        garbageTables.Add(garbageTable);
                //    }
                //    else
                //    {
                //        garbageTable = "Track_" + garbageTable;
                //        garbageTables.Add(garbageTable);
                //    }
                //}
                //rd.Close();
                //con.Close();

                var db = new Services.MsSqlService();
                var Table_Car = db.Get("", "SELECT nID FROM Table_Car WHERE strTEID = '" + strTEID + "'");
                var Table_Car_temp = db.Get("", "SELECT nID FROM Table_Car_temp WHERE strTEID = '" + strTEID + "'");
                if (Table_Car.Rows.Count == 0 && Table_Car_temp.Rows.Count == 0)
                {
                    string garbageTable = strTEID;
                    if (garbageTable.Contains("-"))
                    {
                        garbageTable = "Track__" + garbageTable.Substring(1, garbageTable.Length - 1);
                        gars.Add(garbageTable);
                    }
                    else
                    {
                        garbageTable = "Track_" + garbageTable;
                        gars.Add(garbageTable);
                    }
                }
            }

            /*------------ drop table --------------------*/
            foreach (string garbageTable in gars)
            {
                con = new SqlConnection(conStr);
                cmd = new SqlCommand();
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = "DROP TABLE " + garbageTable + "";
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show(gars.Count + " garbage tables dropped successfully");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //btnDropUnauthTbl.Hide();
        }

        private void btnSingIn_Click(object sender, EventArgs e)
        {
            if (tbUid.Text.Trim() != string.Empty && tbPw.Text.Trim() != string.Empty)
            {
                if (tbUid.Text == "sadmin")
                {
                    if (tbPw.Text == "Qwert3201")
                    {
                        btnDropUnauthTbl.Show();
                    }
                    else
                    {
                        MessageBox.Show("USERNAME or PASSWORD is incorrect");
                    }
                }
                else
                {
                    MessageBox.Show("USERNAME or PASSWORD is incorrect");
                }
            }
            else
            {
                MessageBox.Show("USERNAME and PASSWORD is required!!");
            }
        }
    }
}
