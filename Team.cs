using System.Collections.Generic;

namespace OOPFinal {
    public class Team {
        public string City { get; }
        public string Name { get; }
        public string Abbreviation { get; }
        public string QB { get; }
        public string RB { get; }
        public string WR1 { get; }
        public string WR2 { get; }
        public string TE { get; }
        public string Kicker { get; }
        public string FullName => $"{City} {Name}";

        public Team(string city, string name, string abbreviation, string qb, string rb, string wr1, string wr2, string te, string kicker) {
            City = city;
            Name = name;
            Abbreviation = abbreviation;
            QB = string.IsNullOrWhiteSpace(qb) ? "the quarterback" : qb;
            RB = string.IsNullOrWhiteSpace(rb) ? "the running back" : rb;
            WR1 = string.IsNullOrWhiteSpace(wr1) ? "the wide receiver" : wr1;
            WR2 = string.IsNullOrWhiteSpace(wr2) ? "the slot receiver" : wr2;
            TE = string.IsNullOrWhiteSpace(te) ? "the tight end" : te;
            Kicker = string.IsNullOrWhiteSpace(kicker) ? "the kicker" : kicker;
        }

        public static List<Team> GetAllTeams() => new List<Team> {
            //NFC North
            new Team("Minnesota", "Vikings", "MIN", "Kirk Cousins", "Aaron Jones Sr.", "Justin Jefferson", "Jordan Addison", "T.J. Hockenson", "Will Reichard"),
            new Team("Chicago", "Bears", "CHI", "Caleb Williams", "D'Andre Swift", "Rome Odunze", "Luther Burden III", "Colston Loveland", "Cairo Santos"),
            new Team("Detroit", "Lions", "DET", "Jared Goff", "Jahmyr Gibbs", "Amon-Ra St. Brown", "Jameson Williams", "Sam LaPorta", "Jake Bates"),
            new Team("Green Bay", "Packers", "GB", "Jordan Love", "Josh Jacobs", "Christian Watson", "Matthew Golden", "Tucker Kraft", "Trey Smack"),
            
            //NFC South
            new Team("Carolina", "Panthers", "CAR", "Bryce Young", "Chuba Hubbard", "Tetairoa McMillan", "Jalen Coker", "Tommy Tremble", "Ryan Fitzgerald"),
            new Team("Tampa Bay", "Buccaneers", "TB", "Baker Mayfield", "Bucky Irving", "Emeka Egbuka", "Chris Godwin Jr.", "Cade Otton", "Chase McLaughlin"),
            new Team("New Orleans", "Saints", "NO", "Spencer Rattler", "Alvin Kamara", "Chris Olave", "Devaughn Vele", "Juwan Johnson", "Charlie Smyth"),
            new Team("Atlanta", "Falcons", "ATL", "Andy Dalton", "Bijan Robinson", "Drake London", "Jahan Dotson", "Kyle Pitts Sr.", "Jake Moody"),
            
            //NFC East
            new Team("New York", "Giants", "NYG", "J.J. McCarthy", "Cam Skattebo", "Malik Nabers", "Malachi Fields", "Isaiah Likely", "Dominic Zvada"),
            new Team("Washington", "Commanders", "WAS", "Jayden Daniels", "Austin Ekeler", "Stefon Diggs", "Antonio Williams", "Chig Okonkwo", "Drew Stevens"),
            new Team("Philadelphia", "Eagles", "PHI", "Joe Milton III", "Saquon Barkley", "DeVonta Smith", "Makai Lemon", "Dallas Goedert", "Jake Elliott"),
            new Team("Dallas", "Cowboys", "DAL", "Dak Prescott", "Javonte Williams", "CeeDee Lamb", "George Pickens", "Jake Ferguson", "Brandon Aubrey"),
            
            //NFC West
            new Team("San Francisco", "49ers", "SF", "Brock Purdy", "Christian McCaffrey", "Mike Evans", "Deebo Samuel Sr.", "George Kittle", "Eddy Piñeiro"),
            new Team("Seattle", "Seahawks", "SEA", "Sam Darnold", "Zach Charbonnet", "Jaxon Smith-Njigba", "Cooper Kupp", "AJ Barner", "Jason Myers"),
            new Team("Los Angeles", "Rams", "LAR", "Matthew Stafford", "Kyren Williams", "Konata Mumpfield", "Tutu Atwell", "Tyler Higbee", "Brandon McManus"),
            new Team("Arizona", "Cardinals", "ARI", "Kedon Slovis", "Jeremiyah Love", "Harrison Wallace III", "Reggie Virgil", "Trey McBride", "Chad Ryland"),

            //AFC North
            new Team("Pittsburgh", "Steelers", "PIT", "Mason Rudolph", "Jaylen Warren", "DK Metcalf", "Germie Bernard", "Pat Freiermuth", "Chris Boswell"),
            new Team("Cleveland", "Browns", "CLE", "Shedeur Sanders", "Quinshon Judkins", "KC Concepcion", "Denzel Boston", "Harold Fannin Jr.", "Andre Szmyt"),
            new Team("Baltimore", "Ravens", "BAL", "Jacoby Brissett", "Derrick Henry", "Zay Flowers", "Rashod Bateman", "Mark Andrews", "Riley Patterson"),
            new Team("Cincinnati", "Bengals", "CIN", "Joe Burrow", "Chase Brown", "Ja'Marr Chase", "Tee Higgins", "Mike Gesicki", "Evan McPherson"),
            
            //AFC South
            new Team("Houston", "Texans", "HOU", "C.J. Stroud", "David Montgomery", "Nico Collins", "Xavier Hutchinson", "Dalton Schultz", "Ka'imi Fairbairn"),
            new Team("Indianapolis", "Colts", "IND", "Anthony Richardson Sr.", "Jonathan Taylor", "Laquon Treadwell", "Anthony Gould", "Tyler Warren", "Spencer Shrader"),
            new Team("Jacksonville", "Jaguars", "JAX", "Trevor Lawrence", "Bhayshul Tuten", "Parker Washington", "Jakobi Meyers", "Brenton Strange", "Cam Little"),
            new Team("Tennessee", "Titans", "TEN", "Cam Ward", "Tony Pollard", "Carnell Tate", "Elic Ayomanor", "Gunnar Helm", "Joey Slye"),
            
            //AFC East
            new Team("New England", "Patriots", "NE", "Tommy DeVito", "Rhamondre Stevenson", "Mack Hollins", "Romeo Doubs", "Hunter Henry", "Andy Borregales"),
            new Team("Buffalo", "Bills", "BUF", "Josh Allen", "James Cook III", "DJ Moore", "Khalil Shakir", "Dalton Kincaid", "Tyler Bass"),
            new Team("Miami", "Dolphins", "MIA", "Kyle McCord", "Ollie Gordon II", "Caleb Douglas", "Chris Bell", "Greg Dulcich", "Daniel Carlson"),
            new Team("New York", "Jets", "NYJ", "Geno Smith", "Breece Hall", "Garrett Wilson", "Adonai Mitchell", "Mason Taylor", "Jason Sanders"),
            
            //AFC West
            new Team("Denver", "Broncos", "DEN", "Bo Nix", "Jonah Coleman", "Jaylen Waddle", "Pat Bryant", "Evan Engram", "Wil Lutz"),
            new Team("Kansas City", "Chiefs", "KC", "Patrick Mahomes", "Kenneth Walker III", "Rashee Rice", "Xavier Worthy", "Travis Kelce", "Harrison Butker"),
            new Team("Los Angeles", "Chargers", "LAC", "Justin Herbert", "Omarion Hampton", "Ladd McConkey", "Quentin Johnston", "David Njoku", "Cameron Dicker"),
            new Team("Las Vegas", "Raiders", "LV", "Fernando Mendoza", "Ashton Jeanty", "Tre Tucker", "Jalen Nailor", "Brock Bowers", "Matt Gay")
        };
    }
}