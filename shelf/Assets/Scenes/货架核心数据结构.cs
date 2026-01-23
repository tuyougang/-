using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Search;
//货位数据结构
[Serializable]
public class ShelfLocation
{
    public string locationId;     //货架编号（如A-01-01）
    public string goodsId;        //商品ID
    public int goodsCount;        //商品数量
    public bool isOccupied;       //是否被占用
}
//货架核心数据类
[Serializable]
public class ShelfData
{
    public string shelfId;      //货架唯一标识
    public List<ShelfLocation> locations;
    //所有货位信息
    public Vector3 position;      //货架在场景的位置
    public Quaternion rotation;   //货架在场
}