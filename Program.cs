using Models.Interfaces;
using Services;
using System.ComponentModel;

AppDomain.CurrentDomain.UnhandledException += 
(sender, args) =>
{
    Exception ex = (Exception)args.ExceptionObject;

    Console.WriteLine("Ein unbehandelter Fehler ist aufgetreten.");
    Console.WriteLine(ex.Message);
};

ApplicationConfiguration.Initialize();

const string FILE_PATH = "notes.json";   
var notes = NoteStorage.LoadNotes(FILE_PATH);

var noteManager = new NoteManager();
noteManager.NotesList = new BindingList<INote>(notes);

Application.Run(new Form1(noteManager));

NoteStorage.StoreNotes(noteManager.NotesList.ToList(), FILE_PATH);
