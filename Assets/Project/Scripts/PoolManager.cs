using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    [SerializeField] GameObject playerMainWeaponPrefab;
    [SerializeField] GameObject playerSubPrefab;
    List<GameObject> playerMainWeapons = new List<GameObject>(10);
    List<GameObject> playerSubWeapons = new List<GameObject>(6);

    public enum ObjectType
    {
        PlayerMainWeapon,
        PlayerSubWeapon
    };

    private GameObject GetPrefabForType(ObjectType type)
    {
        switch (type)
        {
            case ObjectType.PlayerMainWeapon:
                return playerMainWeaponPrefab;
            case ObjectType.PlayerSubWeapon:
                return playerSubPrefab;
        }
        return null;
    }

    private List<GameObject> GetListForType(ObjectType type)
    {
        switch (type)
        {
            case ObjectType.PlayerMainWeapon:
                return playerMainWeapons;
            case ObjectType.PlayerSubWeapon:
                return playerSubWeapons;
        }
        return null;
    }

    public GameObject RequestAttackObject(ObjectType type)
    {
        GameObject obj = null;

        List<GameObject> list = GetListForType(type);
        GameObject prefab = GetPrefabForType(type);

        for(int i=0;i<list.Count; i++)
        {
            if (!list[i].activeInHierarchy)
            {
                obj = list[i];
                obj.SetActive(true);
                break;
            }
        }

        if (!obj)
        {
            obj = Instantiate(prefab);
            obj.name = prefab.name;
            obj.transform.SetParent(transform);
            list.Add(obj);
        }

        return obj;
    }
}
