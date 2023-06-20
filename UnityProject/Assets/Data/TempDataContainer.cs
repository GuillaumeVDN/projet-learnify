using System;
using System.Collections.Generic;
using Data.Objects;
using UnityEngine;

namespace Data {
    public class TempDataContainer : MonoBehaviour {
        
        private static TempDataContainer _instance;
        public static TempDataContainer INST {
            get {
                if (_instance == null) _instance = FindObjectOfType<TempDataContainer>();
                return _instance;
            }
        }
        
        public Dictionary<int, Institution> Institutions = new() {
            { 0, new Institution(0, "License", "Institution", "Street", 10, "City", DateTime.MinValue, DateTime.MaxValue) }
        };
        
        public Dictionary<int, Teacher> Teachers = new() {
            { 0, new Teacher(0, "Teacher First Name", "Teacher Last Name", true, DateTime.Today, 0) }
        };
        
        public Dictionary<int, Subject> Subjects = new() {
            { 0, new Subject(0, "Subject") }
        };
        
        public Dictionary<int, Theme> Themes = new() {
            { 0, new Theme(0, "Theme", "Class Level", 0) }
        };
        
        public Dictionary<int, Chapter> Chapters = new() {
            { 0, new Chapter(0, "Chapter", 0) }
        };
        
        public Dictionary<int, Simulation> Simulations = new() {
            { 0, new Simulation(0, "Exercice sur les vecteurs de forces", 0, 0) },
            { 1, new Simulation(1, "Exercice sur les fonctions à deux variables", 0, 0) }
        };
    }
}
