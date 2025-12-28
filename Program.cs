Nokia nokia = new Nokia("123456789", "Nokia 3310", "IMEI123456", 512);
nokia.Ligar();  
nokia.RecebeLigacao();
nokia.InstalarAplicativo("Snake");

Console.WriteLine("\n---------------------------\n");

Iphone iphone = new Iphone("987654321", "iPhone 13", "IMEI987654", 1024);
iphone.Ligar();
iphone.RecebeLigacao();
iphone.InstalarAplicativo("Instagram");