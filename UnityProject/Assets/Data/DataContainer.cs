using System.Collections.Generic;
using Data.Objects;
using UnityEngine;

namespace Data {
    public class DataContainer : MonoBehaviour {
        
        private static DataContainer _instance;
        public static DataContainer INST {
            get {
                if (_instance == null) _instance = FindObjectOfType<DataContainer>();
                return _instance;
            }
        }
        
        public readonly Dictionary<int, Institution> Institutions = new() {
            //{ 0, new Institution(0, "License", "Institution", "Street", 10, "City", DateTime.MinValue, DateTime.MaxValue) },
        };
        
        public readonly Dictionary<int, Teacher> Teachers = new() {
            //{ 0, new Teacher(0, "Teacher First Name", "Teacher Last Name", true, DateTime.Today, 0) }
        };
        
        public readonly Dictionary<int, Subject> Subjects = new() {
            //{ 0, new Subject(0, "Subject0") },
            //{ 1, new Subject(1, "Subject1") }
        };
        
        public readonly Dictionary<int, Theme> Themes = new() {
            //{ 0, new Theme(0, "Theme0", "Level0", 0) },
            //{ 1, new Theme(1, "Theme1", "Level1", 0) }
        };
        
        public readonly Dictionary<int, Chapter> Chapters = new() {
            //{ 0, new Chapter(0, "Chapter0", 0) },
            //{ 1, new Chapter(1, "Chapter1", 0) }
        };
        
        public readonly Dictionary<int, Simulation> Simulations = new() {
            //{ 0, new Simulation(0, "Exercice sur les vecteurs de forces", 0, 0) },
            //{ 1, new Simulation(1, "Exercice sur les fonctions à deux variables", 0, 0) }
        };
    }
}
