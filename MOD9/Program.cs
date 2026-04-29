using System;

class Program
{
    static void Main(string[] args)
    {
        BankTransferConifg Bank = new BankTransferConifg();
        if (Bank.config.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to transfer");
        }
        else
        {
            Console.WriteLine("Masukkan jumlah uang yang akan di transfer");
        }
        double Uang = Convert.ToInt32(Console.ReadLine());
        double Fee = 0;
        if (Uang <= Bank.config.transfer.threshold)
        {
            Fee = Bank.config.transfer.low_fee;
        }
        else
        {
            Fee = Bank.config.transfer.high_fee;
        }

        if (Bank.config.lang == "en")
        {
            Console.WriteLine("Transfer fee =");
            Console.WriteLine("Amount =");
            Console.WriteLine("Selected transfer method: ");
        }
        else
        {
            Console.WriteLine("Biaya transfer = ");
            Console.WriteLine("Total Biaya = ");
            Console.WriteLine("Metode transfer yang dipilih: ");
        }

        if (Bank.config.lang == "en")
        {
            Console.WriteLine("Please Type To Confirm The Transaction");
        }
        else
        {
            Console.WriteLine("Ketik Untuk Mengkonfirmasi Transaksi");

        }

    }
}