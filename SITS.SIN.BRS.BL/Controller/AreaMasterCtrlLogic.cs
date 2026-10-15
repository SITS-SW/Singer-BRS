
using SITS.EKR.Logic.Utility;
using SITS.SIN.BRS.DA;
using SITS.SIN.BRS.Utility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITS.SIN.BRS.BL.Controller
{
    public class AreaMasterCtrlLogic
    {
        SBRSEntities sBRSEntities = new SBRSEntities();

        public List<TBL_AREAMASTER> GetAllAraeMaster()
        {
            var TBL_AreaMASTERList = new List<TBL_AREAMASTER>();

            try
            {
                sBRSEntities.Configuration.ProxyCreationEnabled = false;
                TBL_AreaMASTERList = sBRSEntities.TBL_AREAMASTER.ToList();

                return TBL_AreaMASTERList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AreaMasterCtrlLogic", "GetAllAraeMaster");
                return TBL_AreaMASTERList;
            }
        }

        public List<ItemEntity> GetItemList(int Id)
        {
            var ItemEntityList = new List<ItemEntity>();

            try
            {
                if (Id == 1)
                {
                    var tblChanelList = sBRSEntities.TBL_CHANNEL.ToList();
                    if (tblChanelList.Count > 0)
                    {
                        foreach (var Citem in tblChanelList)
                        {
                            var channelEntity = new ItemEntity();
                            channelEntity.ID = Convert.ToInt32(Citem.ID);
                            channelEntity.Name = Citem.CHANNEL_NAME;
                            channelEntity.Code = Citem.CHANNEL_CODE;
                            channelEntity.ContactNo1 = Citem.BMDCONTACT1;
                            channelEntity.ContactNo2 = Citem.BMDCONTACT2;
                            channelEntity.MangerName = Citem.BMDNAME;
                            channelEntity.MangerEmail = Citem.BMDEMAIL;
                            channelEntity.ISACTIVE = Convert.ToInt32(Citem.ISACTIVE);
                            channelEntity.NOTE = Citem.NOTE;
                            ItemEntityList.Add(channelEntity);
                        }



                    }
                }
                else if (Id == 2)
                {
                    var tblAreaList = sBRSEntities.TBL_AREAMASTER.ToList();
                    if (tblAreaList.Count > 0)
                    {
                        foreach (var Citem in tblAreaList)
                        {
                            var areaEntity = new ItemEntity();
                            areaEntity.ID = Convert.ToInt32(Citem.ID);
                            areaEntity.Name = Citem.NAME;
                            areaEntity.Code = Citem.AREACODE;
                            areaEntity.ContactNo1 = Citem.AMCONTACT1;
                            areaEntity.ContactNo2 = Citem.AMCONTACT2;
                            areaEntity.MangerName = Citem.AMNAME;
                            areaEntity.MangerEmail = Citem.AMEMAIL;
                            areaEntity.ISACTIVE = Convert.ToInt32(Citem.ISACTIVE);
                            areaEntity.NOTE = Citem.NOTE;
                            ItemEntityList.Add(areaEntity);
                        }



                    }
                }
                else if (Id == 3)
                {
                    var tblAreaList = sBRSEntities.TBL_DISTRICTMASTER.ToList();
                    if (tblAreaList.Count > 0)
                    {
                        foreach (var Citem in tblAreaList)
                        {
                            var districtEntity = new ItemEntity();
                            districtEntity.ID = Convert.ToInt32(Citem.ID);
                            districtEntity.Name = Citem.NAME;
                            districtEntity.Code = Citem.DISTRICTCODE;
                            districtEntity.ContactNo1 = Citem.DMCONTACT1;
                            districtEntity.ContactNo2 = Citem.DMCONTACT2;
                            districtEntity.MangerName = Citem.DMNAME;
                            districtEntity.MangerEmail = Citem.DMEMAIL;
                            districtEntity.ISACTIVE = Convert.ToInt32(Citem.ISACTIVE);
                            districtEntity.NOTE = Citem.NOTE;
                            ItemEntityList.Add(districtEntity);
                        }

                    }
                }

                return ItemEntityList;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", ex, "AreaMasterCtrlLogic", "GetItemList");
                return ItemEntityList;
            }
        }
        public ItemEntity GetAreaMasterByID(int Hid, int itemId)
        {
            var itemEntity = new ItemEntity();
            try
            {
                if (Hid == 1)
                {
                    var tbl_Chanel = sBRSEntities.TBL_CHANNEL.Where(x =>
                    x.ID == itemId).FirstOrDefault();
                    if (tbl_Chanel != null)
                    {
                        itemEntity.ID = Convert.ToInt32(tbl_Chanel.ID);
                        itemEntity.Name = tbl_Chanel.CHANNEL_NAME;
                        itemEntity.Code = tbl_Chanel.CHANNEL_CODE;
                        itemEntity.MangerName = tbl_Chanel.BMDNAME;
                        itemEntity.MangerEmail = tbl_Chanel.BMDEMAIL;
                        itemEntity.ContactNo1 = tbl_Chanel.BMDCONTACT1;
                        itemEntity.ContactNo2 = tbl_Chanel.BMDCONTACT2;
                        itemEntity.ISACTIVE = Convert.ToInt32(tbl_Chanel.ISACTIVE);
                        itemEntity.NOTE = tbl_Chanel.NOTE;
                    }
                }
                else if (Hid == 2)
                {
                    var tbl_Chanel = sBRSEntities.TBL_AREAMASTER.Where(x =>
                   x.ID == itemId).FirstOrDefault();
                    if (tbl_Chanel != null)
                    {
                        itemEntity.ID = Convert.ToInt32(tbl_Chanel.ID);
                        itemEntity.Name = tbl_Chanel.NAME;
                        itemEntity.Code = tbl_Chanel.AREACODE;
                        itemEntity.MangerName = tbl_Chanel.AMNAME;
                        itemEntity.MangerEmail = tbl_Chanel.AMEMAIL;
                        itemEntity.ContactNo1 = tbl_Chanel.AMCONTACT1;
                        itemEntity.ContactNo2 = tbl_Chanel.AMCONTACT2;
                        itemEntity.ISACTIVE = Convert.ToInt32(tbl_Chanel.ISACTIVE);
                        itemEntity.NOTE = tbl_Chanel.NOTE;
                    }
                }
                else if (Hid == 3)
                {
                    var tbl_Chanel = sBRSEntities.TBL_DISTRICTMASTER.Where(x =>
                   x.ID == itemId).FirstOrDefault();
                    if (tbl_Chanel != null)
                    {
                        itemEntity.ID = Convert.ToInt32(tbl_Chanel.ID);
                        itemEntity.Name = tbl_Chanel.NAME;
                        itemEntity.Code = tbl_Chanel.DISTRICTCODE;
                        itemEntity.MangerName = tbl_Chanel.DMNAME;
                        itemEntity.MangerEmail = tbl_Chanel.DMEMAIL;
                        itemEntity.ContactNo1 = tbl_Chanel.DMCONTACT1;
                        itemEntity.ContactNo2 = tbl_Chanel.DMCONTACT2;
                        itemEntity.ISACTIVE = Convert.ToInt32(tbl_Chanel.ISACTIVE);
                        itemEntity.NOTE = tbl_Chanel.NOTE;
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogWriter("SITS.SIN.BRS.BL.Controller", e, "AreaMasterCtrlLogic",
                    "GetAreaMasterByID");
            }
            return itemEntity;
        }



        public bool SaveAreaMaster(int Hid, int Id, string AreaCode, string AreaName, string MangerName, string MangerEmail, string contactNo1, string contactNo2, string Note, string CurrentUser, string CurrentLocation)
        {
            var datachange = string.Empty;
            try
            {
                using (var transaction = sBRSEntities.Database.BeginTransaction())
                {
                    try
                    {
                        if (Hid == 1)
                        {

                            var tbL_Channel = sBRSEntities.TBL_CHANNEL.Find(Id);
                            if (tbL_Channel != null)
                            {
                                tbL_Channel.BMDNAME = MangerName;
                                tbL_Channel.BMDEMAIL = MangerEmail;
                                tbL_Channel.BMDCONTACT1 = contactNo1;
                                tbL_Channel.BMDCONTACT2 = contactNo2;
                                tbL_Channel.NOTE = Note;
                                tbL_Channel.MODIFIED_DATETIME = DateTime.Now;
                                tbL_Channel.MODIFIED_USER = CurrentUser;
                                tbL_Channel.MODIFIED_LOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();

                                var siteMasterList = sBRSEntities.TBL_SITEMASTER.Where(x => x.CHANELID == Id).ToList();
                                if (siteMasterList.Count > 0)
                                {
                                    foreach (var item in siteMasterList)
                                    {
                                        item.BDMID = MangerName;
                                        item.BDMEMAIL = MangerEmail;
                                        item.BDMCONTACT1 = contactNo1;
                                        item.BDMCONTACT2 = contactNo2;
                                    }
                                }

                            }
                        }
                        else if (Hid == 2)
                        {
                            var tBL_AREAMASTER = sBRSEntities.TBL_AREAMASTER.Find(Id);
                            if (tBL_AREAMASTER != null)
                            {
                                tBL_AREAMASTER.AMNAME = MangerName;
                                tBL_AREAMASTER.AMEMAIL = MangerEmail;
                                tBL_AREAMASTER.AMCONTACT1 = contactNo1;
                                tBL_AREAMASTER.AMCONTACT2 = contactNo2;
                                tBL_AREAMASTER.NOTE = Note;
                                tBL_AREAMASTER.MODIFIEDDATETIME = DateTime.Now;
                                tBL_AREAMASTER.MODIFIEDBY = CurrentUser;
                                tBL_AREAMASTER.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();

                                var siteMasterList = sBRSEntities.TBL_SITEMASTER.Where(x => x.AREAID == Id).ToList();
                                if (siteMasterList.Count > 0)
                                {
                                    foreach (var item in siteMasterList)
                                    {
                                        item.AMID = MangerName;
                                        item.AREAMEMAIL = MangerEmail;
                                        item.AMCONTACT1 = contactNo1;
                                        item.AMCONTACT2 = contactNo2;
                                    }
                                }

                            }
                        }
                        else if (Hid == 3)
                        {
                            var tbl_district = sBRSEntities.TBL_DISTRICTMASTER.Find(Id);
                            if (tbl_district != null)
                            {
                                tbl_district.DMNAME = MangerName;
                                tbl_district.DMEMAIL = MangerEmail;
                                tbl_district.DMCONTACT1 = contactNo1;
                                tbl_district.DMCONTACT2 = contactNo2;
                                tbl_district.NOTE = Note;
                                tbl_district.MODIFIEDDATETIME = DateTime.Now;
                                tbl_district.MODIFIEDBY = CurrentUser;
                                tbl_district.MODIFIEDLOCATION = CurrentLocation;
                                sBRSEntities.SaveChanges();

                                var siteMasterList = sBRSEntities.TBL_SITEMASTER.Where(x => x.DISTRICTID == Id).ToList();
                                if (siteMasterList.Count > 0)
                                {
                                    foreach (var item in siteMasterList)
                                    {
                                        item.DMID = MangerName;
                                        item.DISTRICTMEMAIL = MangerEmail;
                                        item.DMCONTACT1 = contactNo1;
                                        item.DMCONTACT2 = contactNo2;
                                    }
                                }

                            }
                        }

                        sBRSEntities.SaveChanges();
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "AreaMasterCtrlLogic", "SaveAreaMaster-Transaction");
                        transaction.Rollback();
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "AreaMasterCtrlLogic", "SaveAreaMaster");
                return false;
            }
        }

        public bool CheckAreaCodeDuplicate(int Id, string AreaCode)
        {
            bool isDuplicate = false;

            try
            {
                var AreaMasterList = new List<TBL_AREAMASTER>();
                if (Id == 0)
                {
                    AreaMasterList = sBRSEntities.TBL_AREAMASTER.Where(x => x.AREACODE.ToLower() == AreaCode.ToLower()).ToList();
                }
                else
                {
                    AreaMasterList = sBRSEntities.TBL_AREAMASTER.Where(x => x.AREACODE.ToLower() == AreaCode.ToLower() && x.ID != Id).ToList();
                }


                if (AreaMasterList != null)
                {
                    if (AreaMasterList.Count == 0)
                    {
                        isDuplicate = false;
                    }
                    else
                    {
                        isDuplicate = true;
                    }

                }
                return isDuplicate;
            }
            catch (Exception ex)
            {
                Logger.LogWriter("SITS.SIN.BRS.Logic.Controllers", ex, "AreaMasterCtrlLogic", "SaveAreaMaster-Transaction");
                return isDuplicate;
            }
        }


        public struct ItemEntity
        {
            public int ID { get; set; }
            public string ContactNo1 { get; set; }
            public string ContactNo2 { get; set; }
            public string MangerName { get; set; }
            public string MangerEmail { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string NOTE { get; set; }
            public int ISACTIVE { get; set; }

        }
        public struct AreaMasterAudit
        {

        }
    }
}
