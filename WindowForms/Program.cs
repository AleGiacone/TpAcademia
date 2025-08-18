using System;
using System.Windows.Forms;
using Application.Services; // Ahora debería funcionar
using DTOs;
using Data;
using Domain.Model;

namespace WindowForms
{
    internal static class Program
    {
        //<summary>
        ///  The main entry point for the application.
        //</summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(new Inicio());
        }



    }
}