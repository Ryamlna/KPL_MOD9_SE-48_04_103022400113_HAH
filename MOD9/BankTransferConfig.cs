using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public class BankTransferConifg
{
    public Config config { get; set; }

    string filePath = "bank_transfer_config.json";

    public BankTransferConifg()
    {
        try
        {
            ReadConfigFile();

        }

        catch
        {
            SetDefault();
            WriteConfigFile();

        }

    }

    public void ReadConfigFile()
    {
        string jsonString = File.ReadAllText(filePath);
        config = JsonSerializer.Deserialize<Config>(jsonString);
    }

    public void WriteConfigFile()
    {
        string jsonString = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, jsonString);
    }

    public void SetDefault()
    {
        config = new Config();
        config.lang = "en";
        TRANSFER transfer = new TRANSFER();
        config.transfer = transfer;
        List<string> methods = new List<string>();
        methods.Add("RTO (real-time)");
        methods.Add("SKN");
        methods.Add("RTGS");
        methods.Add("BI FAST");
        config.methods = methods;
        config.confirmation = new Confirmation();
        config.confirmation.en = "yes";
        config.confirmation.id = "ya"; 
    }
}


