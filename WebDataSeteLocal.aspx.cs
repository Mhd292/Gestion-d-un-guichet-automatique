using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prjwebCsADODataSet
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        //declaration des variables globales
        static DataSet setsport;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            setsport = CreeDataSete();
            gridJoueurs.DataSource = setsport.Tables["Equipes"];
            gridJoueurs.DataBind();
        }

        protected DataSet CreeDataSete()
        {
            DataSet mySet = new DataSet();

            //creation des tables
            DataTable myTB = new DataTable("Equipes");

            //cree le champ Refequipe
            DataColumn myCol = new DataColumn("RefEquipe",typeof(Int64));
            myCol.AutoIncrement = true;
            myCol.AutoIncrementSeed = 1;//valeur de depart de l'incrementation
            myCol.AutoIncrementStep = 1;//la valeur de l'ajout
            //sauvegarder le champs
            myTB.Columns.Add(myCol);

            //cree le champ nom
             myCol = new DataColumn("Nom", typeof(String));
            myCol.MaxLength = 50;
            //sauvegarder le champs
            myTB.Columns.Add(myCol);

            //cree le champ ville
            myCol = new DataColumn("Ville", typeof(String));
            myCol.MaxLength = 50;
            //sauvegarder le champs
            myTB.Columns.Add(myCol);

            //cree le champ nom
            myCol = new DataColumn("Budget", typeof(decimal));
            //sauvegarder le champs
            myTB.Columns.Add(myCol);

            //cree le champ Coach
            myCol = new DataColumn("Coach", typeof(String));
            myCol.MaxLength = 50;
            //sauvegarder le champs
            myTB.Columns.Add(myCol);

            //cree index
            DataColumn[] mescles = new DataColumn[1];
            mescles[0]=myTB.Columns["RefEquipe"];
            myTB.PrimaryKey = mescles;

            //remplire la table equipe
            DataRow myRow = myTB.NewRow();
            myRow["Nom"] = "Real De Madril";
            myRow["Ville"] = "Madril";
            myRow["Budget"] = 150000000;
            myRow["Coach"] = "Carlos Anceloti";
            myTB.Rows.Add(myRow);

            myRow = myTB.NewRow();
            myRow["Nom"] = "FC Barca";
            myRow["Ville"] = "Barcelone";
            myRow["Budget"] = 60000000;
            myRow["Coach"] = "xavi";
            myTB.Rows.Add(myRow);

            myRow = myTB.NewRow();
            myRow["Nom"] = "Raja Athletic club";
            myRow["Ville"] = "Casablanca";
            myRow["Budget"] = 15000;
            myRow["Coach"] = "Hassane 2";
            myTB.Rows.Add(myRow);

            //sauvegarder table dans le dataset
            mySet.Tables.Add(myTB);

            DataTable myTB1 = new DataTable("Joueurs");

            return mySet;
        }
    }
}