using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    public class Chapter : ScriptableObject
    {
        public int idChapter;
        public string chapterName;
        public int idTheme;

        public void Init(int _idChapter, string _chapterName, int _idTheme)
        {
            idChapter = _idChapter;
            chapterName = _chapterName;
            idTheme = _idTheme;
        }
    }
}