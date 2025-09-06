using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;


namespace TechTopiaM2
{
    public partial class Sales_Summary : Form
    {
        public Sales_Summary()
        {
            InitializeComponent();
        }

        private void Sales_Summary_Load(object sender, EventArgs e)
        {
          

        }

        private void webView21_Click(object sender, EventArgs e)
        {
           // await webView21.EnsureCoreWebView2Async(null);

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string powerBiHtmlUrl = "https://app.powerbi.com/view?r=eyJrIjoiY2RmOTU2Y2QtNjFjOC00OThhLWI3YmItNzcyNGZkNjA1MzUxIiwidCI6IjIyNjgyN2Q2LWE5ZDAtNDcwZC04YzE1LWIxNDZiMDE5MmQ1MSIsImMiOjh9"; // Your actual URL
            webView21.Source = new Uri(powerBiHtmlUrl);
        }
    }
}
