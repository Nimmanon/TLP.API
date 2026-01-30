using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapCostEstimates
    {

        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
        }

        public class Result
        {
            public string CMATERIAL { get; set; } //ProducID
            public string TMATERIAL { get; set; } //ProductName
            public string CPRDCTGY { get; set; } //ProductCatID
            public string TPRDCTGY { get; set; } // ProductCatName
            public string CCE_ITEM_TYPE { get; set; } //CostTypeID
            public string TCE_ITEM_TYPE { get; set; } //CostTypeName
            public string CPRODUCT { get; set; } //MaterialID
            public string TPRODUCT { get; set; } //MaterialName
            public string CCOST_REV_ELE { get; set; } //OriginalGLID
            public string TCOST_REV_ELE { get; set; } //OriginalGLName
            public string FKVALUQTY { get; set; }
            public string KCMATERIAL_COST { get; set; } //MaterialCost
            public string RCMATERIAL_COST { get; set; } //MaterialCostCurrency
            public string KCSERVICE_COST { get; set; } //ServiceCost
            public string RCSERVICE_COST { get; set; } //ServiceCostCurrency
            public string KCOVERHEAD_COST { get; set; } //OverHeadCost
            public string RCOVERHEAD_COST { get; set; } //OverHeadCostCurrency
            public string KCTOTAL_COST { get; set; } //TotalCost
            public string RCTOTAL_COST { get; set; } //TotalCostCurrency
        }
    }
}
