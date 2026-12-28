using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    Character[] characters = new Character[3];

    Warrior warrior;
    Archer archer;
    Mage mage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characters[0] = warrior;
        characters[1] = archer;
        characters[2] = mage;

        for(int i=0; i<characters.Length; i++)
        {
            characters[i].Attack();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
