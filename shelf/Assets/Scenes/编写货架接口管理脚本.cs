using System;
using System.Collections.Generic;
using UnityEngine;
public class ShelfInterface : MonoBehaviour
{
    [Header("货架基础配置")]
    public ShelfData shelfData;         //货架数据
    //货架状态变更事件（供外部订阅）
    public event Action<ShelfData> OnShelfStateChanged;
    private void Awake()
    {
        //初始化货位数据（示例：生成5个货位）
        shelfData.locations = new List<ShelfLocation>();
        for (int i = 0; i < 5; i++)
        {
            shelfData.locations.Add(new ShelfLocation()
            {
                locationId = $"{shelfData.shelfId} - Loc{i + 1}",
                goodsId = string.Empty,
                goodsCount = 0,
                isOccupied = false
            });
        }
        //记录初始位置和旋转
        shelfData.position = transform.position;
        shelfData.rotation = transform.rotation;
    }
    #region 对外公开接口
    ///<summary>
    ///获取货架完整数据
    ///</summary>
    public ShelfData GetShelfData()
    {
        UpdateShelfTransform();
        return shelfData;
    }
    ///<summary>
    ///更新指定货位的库存信息
    ///</summary>
    public bool UpdateLocationData(string locationId, string goodsId, int count)
    {
        var targetLoc = shelfData.locations.Find(loc => loc.locationId == locationId);
        if (targetLoc == null) return false;
        targetLoc.goodsId = goodsId;
        targetLoc.goodsCount = count;
        targetLoc.isOccupied = count > 0;
        //触发状态变更事件
        OnShelfStateChanged?.Invoke(shelfData);
        return true;
    }
    ///<summary>
    ///重置货架所有货位数据
    ///</summary>
    public void ResetShelfData()
    {
        foreach (var loc in shelfData.locations)
        {
            loc.goodsId = string.Empty;
            loc.goodsCount = 0;
            loc.isOccupied = false;
        }
        OnShelfStateChanged?.Invoke(shelfData);
    }
    #endregion
    #region 内部辅助方法
    // 更新货架的位置和旋转数据
    private void UpdateShelfTransform()
    {
        shelfData.position = transform.position;
        shelfData.rotation = transform.rotation;
    }
}
    #endregion