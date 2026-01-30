using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsShopFloor;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter
{
    public class fnDataShopFloor
    {
        private readonly dbDataCenter_Context db;
        public fnDataShopFloor(dbDataCenter_Context db)
        {
            this.db = db;
        }

        public List<shopfloor_ProductionOrderTaskOperation> GetProductionOrderTaskOperation(Int64 TaskID)
        {
            try
            {
                var q = db.shopfloor_ProductionOrderTaskOperation.FromSqlRaw("EXEC Get_shopfloor_ProductionOrderTaskOperation {0}", TaskID).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<shopfloor_ProductionWorkingTrans> GetProductionWorkingTrans(string Line)
        {
            try
            {
                db.Database.SetCommandTimeout(120);
                var q = db.shopfloor_ProductionWorkingTrans.FromSqlRaw("EXEC Get_shopfloor_ProductionWorkingTrans {0}", Line).ToList();
                
                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<shopfloor_ProductionSupplyReplace> GetProductionSupplyReplace(string fDate, string tDate)
        {
            try
            {
                var q = db.shopfloor_ProductionSupplyReplace.FromSqlRaw("EXEC Get_Shopfloor_SupplyReplace {0},{1}", fDate, tDate).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<shopfloor_SM_Bom_WireOnly> GetShopFloorSmBomWireOnly(Int64? ProductionOrderID)
        {
            try
            {
                if (ProductionOrderID == null)
                {
                    return null;
                }

                var q = db.shopfloor_SM_Bom_WireOnly.FromSqlRaw("EXEC Get_ShopFloor_SM_Bom_WireOnly {0}", ProductionOrderID).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<shopfloor_ProductionSupplyReplace> ProductionOrderSupplyComplete(List<Int64> listProductionOrderID)
        {
            int index = 0;
            List<shopfloor_ProductionSupplyReplace> listProductionOrderSupplyComplete = new List<shopfloor_ProductionSupplyReplace>();

            while (index < listProductionOrderID.Count)
            {
                string filterOrderID = "";
                for (int i = index; i < listProductionOrderID.Count; i++)
                {
                    if ((filterOrderID + "," + listProductionOrderID[i].ToString()).Length <= 3000)
                    {
                        index = i + 1;
                        filterOrderID = filterOrderID.Length > 0 ? (filterOrderID + "," + listProductionOrderID[i].ToString()) : listProductionOrderID[i].ToString();
                    }
                    else
                    {
                        index = i;
                        break;
                    }
                }

                #region ดึงข้อมูล
                var q = db.shopfloor_ProductionSupplyReplace.FromSqlRaw("EXEC Get_Shopfloor_SupplyByProductionOrderList {0}", filterOrderID).ToList();

                listProductionOrderSupplyComplete.AddRange(q);

                #endregion
            }

            return listProductionOrderSupplyComplete;
        }
    }
}
