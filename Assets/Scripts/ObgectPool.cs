using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class ObgectPool
{
    public GameObject prefab;
    public Transform container;
   
    public List<GameObject> objects;
    
    public ObgectPool(GameObject prefab, Transform conteiner, int count)
    {
        this.prefab = prefab;
        this.container = conteiner;
        objects = new List<GameObject>(count);

        if (count <= 0)
            CreatePool(5);
        else
            CreatePool(count);
    }

    private void CreatePool(int count)
    {
        for (int i = 0; i < count; i++) 
            objects.Add(CreateObjects());
    }

    private GameObject CreateObjects(bool DefaultSetActive = false)
    {
        var obg = Object.Instantiate(prefab, container);
        obg.gameObject.SetActive(DefaultSetActive);
        return obg;
    }

    public bool HasFreeElements(out GameObject element)
    {
        foreach (var item in objects)
        {
            if (item != null && !item.activeInHierarchy)
            {
                element = item;
                item.SetActive(true);
                return true;
            }
        }

        element = null;
        return false;
    }

    public GameObject GetFreeElement()
    {
        if (HasFreeElements(out var element))
            return element;
        else
            return CreateObjects(true);
    }
}
