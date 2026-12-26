using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace hafıza_oyunu_31
{
    public partial class Form1 : Form
    {
        bool oyunBasladi = false;   
        private PictureBox firstClicked = null;            
        private PictureBox secondClicked = null;          



        private Random rnd = new Random();                // Rastgele sayı üretmek için kullanılan Random nesnesi

        int gecenSure = 0;             

        SoundPlayer clickSound;                           
        SoundPlayer dogruSound;                            
        SoundPlayer yanlisSound;                          
        public Form1()
        {
            InitializeComponent();

            clickSound = new SoundPlayer(Properties.Resources.click);    
            dogruSound = new SoundPlayer(Properties.Resources.dogru);    
            yanlisSound = new SoundPlayer(Properties.Resources.yanlis);  

            
            eslesmeTimer.Interval = 1000;               
            eslesmeTimer.Tick += EslesmeTimer_Tick;          // Timer her tetiklendiğinde çalışacak metot bağlanır

            gecenSure = 0;                           
            lblSure.Text = "Süre: 00:00";             
            //sureTimer.Start();

            
           
            GuncelleBestSure();                      
                                                     


        }

        private void YeniOyunBaslat()          
        {
            if (!oyunBasladi) return;          
            eslesmeTimer.Stop();               // Olası açık eşleşme timer’ı durdurulur

            firstClicked = null;             
            secondClicked = null;

            
            gecenSure = 0;                        
            lblSure.Text = "Süre: 00:00";             
            sureTimer.Stop();                          
            sureTimer.Start();                         

            
            
            List<string> cardIDs = new List<string>()
    {
        "resim1","resim1",
        "resim2","resim2",
        "resim3","resim3",
        "resim4","resim4",
        "resim5","resim5",
        "resim6","resim6",
        "resim7","resim7",
        "resim8","resim8"
    };

            
            // Kartların sırasını rastgele karıştıran döngü
            for (int i = cardIDs.Count - 1; i > 0; i--)        
            {
                
                int j = rnd.Next(i + 1);                     //0 ile i arasında rastgele sayı üretir
                
                string temp = cardIDs[i];
                cardIDs[i] = cardIDs[j];
                cardIDs[j] = temp;
            }

            int indexID = 0;               

            // Kartlara sırayla ID lerini dağıt
            foreach (Control control in tableLayoutPanel1.Controls) // TableLayoutPanel içindeki tüm kontroller dolaşılır       
            {
                PictureBox pb = control as PictureBox;           
                if (pb != null)                                  
                {
                    pb.Tag = cardIDs[indexID];                    
                    pb.Image = Properties.Resources.arkayuz;       
                    pb.Enabled = true;                             
                    
                    pb.Click -= Kart_Click;               // Aynı event birden fazla eklenmesin diye önce kaldırılır
                    pb.Click += Kart_Click;               

                    indexID++;                            
                }
            }
        }
        
        
        
        private void Kart_Click(object sender, EventArgs e)
        {
            
            
            KartTiklamayiIsle(sender);                          // Tıklanan sender nesnesi overload edilmiş metoda gönderilir
        }
        
        private void KartTiklamayiIsle(object sender)            
        {
            
            KartTiklamayiIsle(sender as PictureBox);            
        }
        
        
        private void KartTiklamayiIsle(PictureBox pb)   //fonksiyonun parametreleri farklı olduğu için fonksiyon aşırı yükleme
        {
            if (pb == null) return;                     
            if (!oyunBasladi) return;                   
            if (eslesmeTimer.Enabled) return;  
            // Eşleşme devam ederken tıklama engellenir
            
            clickSound.Play();                           

            string kartID = (string)pb.Tag;                    

            if (pb.Image == (Image)Properties.Resources.ResourceManager.GetObject(kartID))
                return;                                               // Kart zaten açıksa tekrar tıklanması engellenir

            pb.Image = (Image)Properties.Resources.ResourceManager.GetObject(kartID);  // Kartın ön yüzü gösterilir

            if (firstClicked == null)                            
            {
                firstClicked = pb;                               
                return;
            }

            secondClicked = pb;                                      
            EslesmeyiKontrolEt();                                   
        }
        private void EslesmeyiKontrolEt()                  
        {
            
            if ((string)firstClicked.Tag == (string)secondClicked.Tag)
            {
                //dogruSound.Stop();
                dogruSound.Play();                      

                firstClicked.Enabled = false;               
                secondClicked.Enabled = false;

                firstClicked = null;                         
                secondClicked = null;

                CheckForWinner();                            
            }
            else
            {
                //yanlisSound.Stop();
                yanlisSound.Play();                           
                eslesmeTimer.Start();                         
            }
        }


        
        private void EslesmeTimer_Tick(object sender, EventArgs e)
        {
            eslesmeTimer.Stop();                                  

            if (firstClicked != null && secondClicked != null)     
            {
                firstClicked.Image = Properties.Resources.arkayuz;  
                secondClicked.Image = Properties.Resources.arkayuz;
            }

            firstClicked = null;             
            secondClicked = null;
        }
        
        private void CheckForWinner()          
        {
            
            foreach (Control control in tableLayoutPanel1.Controls)  // Tüm kartlar kontrol edilir
            {
                if (control is PictureBox pb && pb.Enabled)           // Eğer hâlâ aktif kart varsa oyun bitmemiştir
                    return;
            }

            sureTimer.Stop();                                   

            int best = Properties.Settings.Default.BestTime;      

            if (best == 0 || gecenSure < best)                       
            {
                Properties.Settings.Default.BestTime = gecenSure;   
                Properties.Settings.Default.Save();                 

                MessageBox.Show(
                    $"🎉 YENİ REKOR!\n {lblSure.Text}",
                    "Tebrikler"
                );
            }
            else
            {
                MessageBox.Show(
                    $"Tebrikler!\n {lblSure.Text}",
                    "Oyun Bitti"
                );
            }
            // En iyi süre etiketi güncellenir
            GuncelleBestSure(); 

            DialogResult sonuc = MessageBox.Show(
                "Yeni oyun başlasın mı?",
                "Devam",
                MessageBoxButtons.YesNo
            );

            if (sonuc == DialogResult.Yes)
            {
                YeniOyunBaslat();
            }
        }

        private void sureTimer_Tick(object sender, EventArgs e)    
        {
            gecenSure++;                         

            int dakika = gecenSure / 60;            
            int saniye = gecenSure % 60;             

            lblSure.Text = $"Süre: {dakika:D2}:{saniye:D2}";       
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)            
        {
            YeniOyunBaslat();                     
        }

        private void GuncelleBestSure()                    
        {
            int best = Properties.Settings.Default.BestTime;         

            if (best == 0)              
            {
                lblBest.Text = "En İyi Süre: --:--";
            }
            else              
            {
                int dk = best / 60;
                int sn = best % 60;
                lblBest.Text = $"En İyi Süre: {dk:D2}:{sn:D2}";
            }
        }

        private void OyunuBaslat()      // kapsülleme
        {
            oyunBasladi = true;                

            gecenSure = 0;                        
            lblSure.Text = "Süre: 00:00";          

            sureTimer.Stop();                         
            sureTimer.Start();

            YeniOyunBaslat();           
        }

        private void btnBasla_Click(object sender, EventArgs e)           
        {
            //oyunBasladi = true;
            //gecenSure = 0;
            //lblSure.Text = "Süre: 00:00";
            //sureTimer.Start();   
            //YeniOyunBaslat();
            OyunuBaslat();      

        }
    }
}
