using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class CharacterEvents
{
    // buat damage
    public static UnityAction<GameObject, int> characterDamaged;

    // buat heal
    public static UnityAction<GameObject, int> characterHealed;
}

