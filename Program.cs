using Services;
using System;
using System.Windows.Forms;

AppDomain.CurrentDomain.UnhandledException += 
(sender, args) =>
{
    Exception ex = (Exception)args.ExceptionObject;

    Console.WriteLine("Ein unbehandelter Fehler ist aufgetreten.");
    Console.WriteLine(ex.Message);
};

ApplicationConfiguration.Initialize();
Application.Run(new Form1(new NoteManager()));


