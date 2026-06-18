using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum RepairByType
{
    ByTime,//根据时间周期保养
    ByKm,//根据里程周期保养
}

public class CarRepairItem
{
    public CarRepairItem(string Name, RepairByType repairByType, float repairInterval, float lastRepair, DateTime lastRepairTime)
    {
        this.Name = Name;
        this.repairByType = repairByType;
        this.repairInterval = repairInterval;
        if(repairByType == RepairByType.ByKm)
        {
            lastRepairKm = lastRepair;
            nextRepairKm = lastRepair+ repairInterval;
        }
        else
        {
            this.lastRepairTime = lastRepairTime;
            nextRepairTime = lastRepairTime.AddYears((int)repairInterval);
        }
    }
    public string Name;//例如 刹车油
    public RepairByType repairByType;
    public float repairInterval;//保养间隔 年份或者公里数(万公里)
    public DateTime lastRepairTime;//上次保养时间
    public DateTime nextRepairTime;//下次保养时间
    public float lastRepairKm;//上次保养里程数
    public float nextRepairKm;//下次保养里程数
}

public class RepairCar : MonoBehaviour
{
    //翼虎保养项目列表
    private Dictionary<string, CarRepairItem> car1RepairItemsDic = new Dictionary<string, CarRepairItem>()
    {
        {"机油机滤",new CarRepairItem("机油机滤",RepairByType.ByKm,1f,7.5f,DateTime.Now)},
        {"空调滤芯",new CarRepairItem("空调滤芯",RepairByType.ByTime,1f,-1f,new DateTime(2024,4,1))},
        {"火花塞",new CarRepairItem("火花塞",RepairByType.ByKm,8f,5.8f,DateTime.Now)},
        {"刹车油",new CarRepairItem("刹车油",RepairByType.ByKm,6f,5.8f,DateTime.Now)},
        {"燃油滤芯",new CarRepairItem("燃油滤芯",RepairByType.ByKm,8f,5.8f,DateTime.Now)},
        {"变速箱油",new CarRepairItem("变速箱油",RepairByType.ByKm,6f,5.8f,DateTime.Now)},
        {"防冻冷却液",new CarRepairItem("防冻冷却液",RepairByType.ByTime,5f,-1f,new DateTime(2023,9,30))},
        {"正时皮带套装",new CarRepairItem("正时皮带套装",RepairByType.ByTime,10f,-1f,new DateTime(2023,9,30))},
        {"发电机皮带",new CarRepairItem("发电机皮带",RepairByType.ByTime,8f,-1f,new DateTime(2024,12,22))},
        {"空气滤芯",new CarRepairItem("空气滤芯",RepairByType.ByTime,2f,-1f,new DateTime(2024,12,2))},
        {"轮胎",new CarRepairItem("轮胎",RepairByType.ByKm,8f,7.5f,DateTime.Now)},
    };

    //速腾保养项目列表
    private Dictionary<string, CarRepairItem> car2RepairItemsDic = new Dictionary<string, CarRepairItem>()
    {
        {"机油机滤",new CarRepairItem("机油机滤",RepairByType.ByKm,1f,9.3f,DateTime.Now)},
        {"空调滤芯",new CarRepairItem("空调滤芯",RepairByType.ByTime,1f,-1f,new DateTime(2024,4,1))},
        {"火花塞",new CarRepairItem("火花塞",RepairByType.ByKm,8f,7.5f,DateTime.Now)},
        {"刹车油",new CarRepairItem("刹车油",RepairByType.ByKm,6f,9.3f,DateTime.Now)},
        {"燃油滤芯",new CarRepairItem("燃油滤芯",RepairByType.ByKm,8f,7.5f,DateTime.Now)},
        {"变速箱油",new CarRepairItem("变速箱油",RepairByType.ByKm,6f,7.5f,DateTime.Now)},
        {"防冻冷却液",new CarRepairItem("防冻冷却液",RepairByType.ByTime,5f,-1f,new DateTime(2020,1,25))},
        {"发电机皮带",new CarRepairItem("发电机皮带",RepairByType.ByTime,8f,-1f,new DateTime(2020,1,11))},
        {"空气滤芯",new CarRepairItem("空气滤芯",RepairByType.ByTime,2f,-1f,new DateTime(2023,10,1))},
        {"轮胎",new CarRepairItem("轮胎",RepairByType.ByKm,8f,6f,DateTime.Now)},
    };

    [SerializeField] private TMP_Text TobeRepairText;
    [SerializeField] private TMP_Text HistoryRepairText;
    [SerializeField] private TMP_InputField newKmInput;

    [SerializeField] private Button FordBtn;
    [SerializeField] private GameObject FordSelect;
    [SerializeField] private Button VWBtn;
    [SerializeField] private GameObject VWSelect;


    int selectCarIndex = 1;//1 翼虎 2 速腾
    DateTime curDay;
    float curCarKm = 0f;

    private void Start()
    {
        curDay = DateTime.Today;

        FordBtn.onClick.AddListener(OnFordBtnClick);
        VWBtn.onClick.AddListener(OnVWBtnClick);

        OnFordBtnClick();
        newKmInput.onEndEdit.AddListener(OnKmEndEdit);
    }

    private void OnKmEndEdit(string newKm)
    {
        if(newKm.Equals(""))
        {
            newKmInput.text = curCarKm.ToString();
            return;
        }

        float newKmInt = float.Parse(newKm);
        curCarKm = newKmInt;
        if (1 == selectCarIndex)
        {
            //翼虎
            PlayerPrefs.SetFloat("FordKm", curCarKm);

            //Check Interval
            foreach (var item in car1RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curItem.nextRepairKm <= curCarKm)
                    {
                        curItem.lastRepairKm = curItem.nextRepairKm;
                        curItem.nextRepairKm = curItem.nextRepairKm + curItem.repairInterval;
                    }
                }
                else
                {
                    if (curItem.nextRepairTime <= curDay)
                    {
                        curItem.lastRepairTime = curItem.nextRepairTime;
                        curItem.nextRepairTime = curItem.nextRepairTime.AddYears((int)curItem.repairInterval);
                    }
                }
            }

            PlayerPrefs.SetString("FordRepairItems", JsonConvert.SerializeObject(car1RepairItemsDic));

            string linqiShow = "";
            //筛选临期项目
            foreach (var item in car1RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curCarKm + 0.04f >= curItem.nextRepairKm)
                    {
                        //400公里以内临期提醒
                        linqiShow += curItem.Name + ": 下次维修公里数->" + curItem.nextRepairKm + "万公里\n";
                    }
                }
                else
                {
                    if (curDay.AddDays(15) >= curItem.nextRepairTime)
                    {
                        //15天以内临期提醒
                        linqiShow += curItem.Name + ": 下次维修时间->" + curItem.nextRepairTime.ToString("yyyy年MM月dd日") + "\n";
                    }
                }
            }
            TobeRepairText.text = linqiShow;
            linqiShow = "";
            foreach (var item in car1RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    linqiShow += curItem.Name + ": 上次维修公里数->" + curItem.lastRepairKm + "万公里\n";
                }
                else
                {
                    linqiShow += curItem.Name + ": 上次维修时间->" + curItem.lastRepairTime.ToString("yyyy年MM月dd日") + "\n";
                }
            }
            HistoryRepairText.text = linqiShow;
        }
        else
        {
            //速腾
            PlayerPrefs.SetFloat("VWKm", curCarKm);

            //Check Interval
            foreach (var item in car2RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curItem.nextRepairKm <= curCarKm)
                    {
                        curItem.lastRepairKm = curItem.nextRepairKm;
                        curItem.nextRepairKm = curItem.nextRepairKm + curItem.repairInterval;
                    }
                }
                else
                {
                    if (curItem.nextRepairTime <= curDay)
                    {
                        curItem.lastRepairTime = curItem.nextRepairTime;
                        curItem.nextRepairTime = curItem.nextRepairTime.AddYears((int)curItem.repairInterval);
                    }
                }
            }

            PlayerPrefs.SetString("VWRepairItems", JsonConvert.SerializeObject(car2RepairItemsDic));

            string linqiShow = "";
            //筛选临期项目
            foreach (var item in car2RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curCarKm + 0.04f >= curItem.nextRepairKm)
                    {
                        //400公里以内临期提醒
                        linqiShow += curItem.Name + ": 下次维修公里数->" + curItem.nextRepairKm + "万公里\n";
                    }
                }
                else
                {
                    if (curDay.AddDays(15) >= curItem.nextRepairTime)
                    {
                        //15天以内临期提醒
                        linqiShow += curItem.Name + ": 下次维修时间->" + curItem.nextRepairTime.ToString("yyyy年MM月dd日") + "\n";
                    }
                }
            }
            TobeRepairText.text = linqiShow;
            linqiShow = "";
            foreach (var item in car2RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    linqiShow += curItem.Name + ": 上次维修公里数->" + curItem.lastRepairKm + "万公里\n";
                }
                else
                {
                    linqiShow += curItem.Name + ": 上次维修时间->" + curItem.lastRepairTime.ToString("yyyy年MM月dd日") + "\n";
                }
            }
            HistoryRepairText.text = linqiShow;
        }
    }

    bool isFirstGetFord = true;
    private void OnFordBtnClick()
    {
        selectCarIndex = 1;
        FordSelect.SetActive(true);
        FordBtn.gameObject.SetActive(false);
        VWSelect.SetActive(false);
        VWBtn.gameObject.SetActive(true);
        curCarKm = PlayerPrefs.GetFloat("FordKm", 7.6f);
        newKmInput.text = curCarKm.ToString();

        if (isFirstGetFord)
        {
            isFirstGetFord = false;

            string FordRepairItems = PlayerPrefs.GetString("FordRepairItems", "");
            if (!FordRepairItems.Equals(""))
            {
                car1RepairItemsDic = JsonConvert.DeserializeObject<Dictionary<string, CarRepairItem>>(FordRepairItems);
            }

            //Check Interval
            foreach (var item in car1RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curItem.nextRepairKm <= curCarKm)
                    {
                        curItem.lastRepairKm = curItem.nextRepairKm;
                        curItem.nextRepairKm = curItem.nextRepairKm + curItem.repairInterval;
                    }
                }
                else
                {
                    if (curItem.nextRepairTime <= curDay)
                    {
                        curItem.lastRepairTime = curItem.nextRepairTime;
                        curItem.nextRepairTime = curItem.nextRepairTime.AddYears((int)curItem.repairInterval);
                    }
                }
            }

            PlayerPrefs.SetString("FordRepairItems", JsonConvert.SerializeObject(car1RepairItemsDic));
        }

        string linqiShow = "";
        //筛选临期项目
        foreach (var item in car1RepairItemsDic)
        {
            CarRepairItem curItem = item.Value;
            if (curItem.repairByType == RepairByType.ByKm)
            {
                if (curCarKm+ 0.04f >= curItem.nextRepairKm)
                {
                    //400公里以内临期提醒
                    linqiShow += curItem.Name + ": 下次维修公里数->" + curItem.nextRepairKm + "万公里\n";
                }
            }
            else
            {
                if (curDay.AddDays(15)>= curItem.nextRepairTime)
                {
                    //15天以内临期提醒
                    linqiShow += curItem.Name + ": 下次维修时间->" + curItem.nextRepairTime.ToString("yyyy年MM月dd日") + "\n";
                }
            }
        }
        TobeRepairText.text = linqiShow;
        linqiShow = "";
        foreach (var item in car1RepairItemsDic)
        {
            CarRepairItem curItem = item.Value;
            if (curItem.repairByType == RepairByType.ByKm)
            {
                linqiShow += curItem.Name + ": 上次维修公里数->" + curItem.lastRepairKm + "万公里\n";
            }
            else
            {
                linqiShow += curItem.Name + ": 上次维修时间->" + curItem.lastRepairTime.ToString("yyyy年MM月dd日") + "\n";
            }
        }
        HistoryRepairText.text = linqiShow;

    }

    bool isFirstGetVW = true;
    private void OnVWBtnClick()
    {
        selectCarIndex = 2;
        FordSelect.SetActive(false);
        FordBtn.gameObject.SetActive(true);
        VWSelect.SetActive(true);
        VWBtn.gameObject.SetActive(false);
        curCarKm = PlayerPrefs.GetFloat("VWKm", 9.8f);
        newKmInput.text = curCarKm.ToString();

        if (isFirstGetVW)
        {
            isFirstGetVW = false;

            string FordRepairItems = PlayerPrefs.GetString("VWRepairItems", "");
            if (!FordRepairItems.Equals(""))
            {
                car2RepairItemsDic = JsonConvert.DeserializeObject<Dictionary<string, CarRepairItem>>(FordRepairItems);
            }

            //Check Interval
            foreach (var item in car2RepairItemsDic)
            {
                CarRepairItem curItem = item.Value;
                if (curItem.repairByType == RepairByType.ByKm)
                {
                    if (curItem.nextRepairKm <= curCarKm)
                    {
                        curItem.lastRepairKm = curItem.nextRepairKm;
                        curItem.nextRepairKm = curItem.nextRepairKm + curItem.repairInterval;
                    }
                }
                else
                {
                    if (curItem.nextRepairTime <= curDay)
                    {
                        curItem.lastRepairTime = curItem.nextRepairTime;
                        curItem.nextRepairTime = curItem.nextRepairTime.AddYears((int)curItem.repairInterval);
                    }
                }
            }

            PlayerPrefs.SetString("VWRepairItems", JsonConvert.SerializeObject(car2RepairItemsDic));
        }

        string linqiShow = "";
        //筛选临期项目
        foreach (var item in car2RepairItemsDic)
        {
            CarRepairItem curItem = item.Value;
            if (curItem.repairByType == RepairByType.ByKm)
            {
                if (curCarKm + 0.04f >= curItem.nextRepairKm)
                {
                    //400公里以内临期提醒
                    linqiShow += curItem.Name + ": 下次维修公里数->" + curItem.nextRepairKm + "万公里\n";
                }
            }
            else
            {
                if (curDay.AddDays(15)>= curItem.nextRepairTime)
                {
                    //15天以内临期提醒
                    linqiShow += curItem.Name + ": 下次维修时间->" + curItem.nextRepairTime.ToString("yyyy年MM月dd日") + "\n";
                }
            }
        }
        TobeRepairText.text = linqiShow;
        linqiShow = "";
        foreach (var item in car2RepairItemsDic)
        {
            CarRepairItem curItem = item.Value;
            if (curItem.repairByType == RepairByType.ByKm)
            {
                linqiShow += curItem.Name + ": 上次维修公里数->" + curItem.lastRepairKm + "万公里\n";
            }
            else
            {
                linqiShow += curItem.Name + ": 上次维修时间->" + curItem.lastRepairTime.ToString("yyyy年MM月dd日") + "\n";
            }
        }
        HistoryRepairText.text = linqiShow;

    }
}