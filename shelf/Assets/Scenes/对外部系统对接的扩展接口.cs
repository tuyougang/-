using System.Collections;
using UnityEngine;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using JetBrains.Annotations;
public class ShelfNetworkInterface : MonoBehaviour
{
    [Header("本地配置")]
    public string localJsonPath = "Assets/StreamingAssets/ShelfData.json";
    private ShelfInterface _shelfInterface;
    private void Start()
    {
        _shelfInterface = GetComponent<ShelfInterface>();
        //保持原有事件订货逻辑
        _shelfInterface.OnShelfStateChanged += UploadShelfDataToServer;
    }
    ///<summary>
    ///保存货架数据到本地的JSON文件
    ///</summary>
    public void UploadShelfDataToServer(ShelfData data)
    {
        //直接同步保存，无需协程
        SaveShelfDataToLocal(data);
    }
    ///<summary>
    ///从本地JSON文件加载货架数据
    ///</summary>
    public void SaveShelfDataFromServer(string shelfId)
    {
        StartCoroutine(LoadShelfDataFromLocalCoroutine(shelfId));
    }
    #region 本地文件读写逻辑
    /// <summary>
    /// 同步保存数据到本地JSON
    /// </summary>
    public void SaveShelfDataToLocal(ShelfData data)
    {
        try
        {
            //序列化ShelfData为JSON字符串
            string jsonData = JsonUtility.ToJson(data, true); //true: 格式化JSON，方便阅读
            //确保StreamingAssets文件夹存在（不存在则创建）
            string dirPath = Path.GetDirectoryName(localJsonPath);
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
            //写入文件
            File.WriteAllText(localJsonPath, jsonData, Encoding.UTF8);
            Debug.Log("数据已保存到本地JSON：" + localJsonPath);
            }  
        catch (System.Exception e)
            { 
            Debug.LogError("保存本地JSON失败;" + e.Message);
            }
         }

    private IEnumerator LoadShelfDataFromLocalCoroutine(string shelfId)
    {
        return LoadShelfDataFromLocalCoroutine(shelfId, _shelfInterface);
    }

    ///<summary>
    ///协程加载本地JSON数据（模拟异步加载）
    ///</summary>
    private IEnumerator LoadShelfDataFromLocalCoroutine(string shelfId, ShelfInterface _shelfInterface)
    {
        //模拟网络延迟
        yield return new WaitForSeconds(0.5f);
        try
        {
            //检查文件是否存在
            if (!File.Exists(localJsonPath))
            {
                Debug.LogError("本地JSON文件不存在：" + localJsonPath);
                yield break;
            }
            //读取JSON文件内容
            string jsonData = File.ReadAllText(localJsonPath, Encoding.UTF8);
            //反序列化为ShelfData
            ShelfData receivedData = JsonUtility.FromJson<ShelfData>(jsonData);
            //这里可以根据shelfId筛选数据（如果JSON里有多个货架数据）
            //示例：假设JSON是数组，需自定义解析逻辑，当前代码适配单个ShelfData
            if (receivedData != null && receivedData.shelfId == shelfId)
            {
                //更新本地货架数据
                Debug.Log("从本地加载数据成功：" + shelfId);
            }
            else
            {
                Debug.LogWarning("未找到对应shelfId的数据：" + shelfId);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("加载本地JSON失败：" + e.Message);
        }
    }
    #endregion
}