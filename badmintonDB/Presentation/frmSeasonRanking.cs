using badmintonDB.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace badmintonDB.Presentation
{
    public partial class frmSeasonRanking : Form
    {
        int selectedSeason;
        public frmSeasonRanking(int seasonId)
        {
            InitializeComponent();
            selectedSeason = seasonId;
        }
        


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {




        }

        private void frmSeasonRanking_Load(object sender, EventArgs e)
        {
            try
            {
                Season season = new Season(selectedSeason);
                List<Match> matches = season.ReadAllMatchesFilter();
                List<Player> allPlayers = new Player().ReadAllPlayers();

               
                List<Player> rankingPlayers = new List<Player>();
                List<int> points = new List<int>();
                List<int> finalsPlayed = new List<int>();
                List<int> tournamentsWon = new List<int>();

                foreach (Player p in allPlayers)
                {
                    int playerPoints = 0;
                    int playerFinals = 0;
                    int playerWins = 0;

                    List<int> processedTournaments = new List<int>();

                    foreach (Match match in matches)
                    {
                        int tournamentId = match.tournamentMatch.IdTournament;

                        
                        if (processedTournaments.Contains(tournamentId))
                            continue;

                        List<Match> tournamentMatches = new List<Match>();
                        for (int i = 0; i < matches.Count; i++)
                        {
                            if (matches[i].tournamentMatch.IdTournament == tournamentId)
                            {
                                tournamentMatches.Add(matches[i]);
                            }
                        }

                        char highestRound = '\0';
                        bool playerWonFinal = false;

                        for (int i = 0; i < tournamentMatches.Count; i++)
                        {
                            Match m = tournamentMatches[i];
                            List<Player> participants = season.GetPlayersByMatch(m.idMatch);
                            bool participated = false;

                            for (int j = 0; j < participants.Count; j++)
                            {
                                if (participants[j].IdPlayer == p.IdPlayer)
                                {
                                    participated = true;
                                    break;
                                }
                            }

                            if (participated)
                            {
                                
                                if (m.round == 'F')
                                {
                                    highestRound = 'F';
                                    if (m.winner.IdPlayer == p.IdPlayer)
                                    {
                                        playerWonFinal = true;
                                    }
                                }
                                else if (m.round == 'S' && highestRound != 'F')
                                {
                                    highestRound = 'S';
                                }
                                else if (m.round == 'Q' && highestRound != 'F' && highestRound != 'S')
                                {
                                    highestRound = 'Q';
                                }
                            }
                        }

                        
                        if (highestRound != '\0')
                        {
                            switch (highestRound)
                            {
                                case 'F':
                                    playerFinals++;
                                    if (playerWonFinal)
                                    {
                                        playerPoints += 100;
                                        playerWins++;
                                    }
                                    else
                                    {
                                        playerPoints += 50;
                                    }
                                    break;
                                case 'S':
                                    playerPoints += 25;
                                    break;
                                case 'Q':
                                    playerPoints += 10;
                                    break;
                            }
                            processedTournaments.Add(tournamentId); 
                        }
                    }

                    if (playerPoints > 0 || playerFinals > 0 || playerWins > 0)
                    {
                        rankingPlayers.Add(p);
                        points.Add(playerPoints);
                        finalsPlayed.Add(playerFinals);
                        tournamentsWon.Add(playerWins);
                    }
                }

                
                for (int i = 0; i < rankingPlayers.Count; i++)
                {
                    dataGridView1.Rows.Add(
                        rankingPlayers[i].PlayerName,
                        points[i],
                        tournamentsWon[i],
                        finalsPlayed[i]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ranking: " + ex.Message);
            }
        }




    }
}
