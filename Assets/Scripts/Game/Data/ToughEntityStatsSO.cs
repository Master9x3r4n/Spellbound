using System.Collections.Generic;
using UnityEngine;

public class ToughEntityStatsSO
{
    [SerializeField] private List<WeaknessType> _weaknesses;
    
    private List<WeaknessType> Weaknesses => _weaknesses;
}
