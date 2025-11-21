
using Sitecore.Data;
using Sitecore.Data.Comparers;
using Sitecore.Data.Items;
using Sitecore.SecurityModel;
using System;
using System.Collections.Generic;

namespace BG.Feature.Redirect.Services
{
    public class TreeComparerService : IComparer<Item>, IEqualityComparer<Item>
    {
        protected readonly Dictionary<ID, IComparer<Item>> Comparers = new Dictionary<ID, IComparer<Item>>();

        public virtual int Compare(Item x, Item y)
        {
            if (x.ID == y.ID)
                return 0;
            int num;
            using (new SecurityDisabler())
            {
                Item parent = x.Parent;
                if (parent.ID != y.ParentID)
                {
                    string longId1 = x.Paths.LongID;
                    string longId2 = y.Paths.LongID;
                    if (longId1.StartsWith(longId2))
                        num = -1;
                    else if (!longId2.StartsWith(longId1))
                    {
                        string[] strArray1 = longId1.Split('/');
                        string[] strArray2 = longId2.Split('/');
                        int index = Math.Min(strArray1.Length, strArray2.Length) - 1;
                        while (strArray1[index] != strArray2[index])
                            --index;
                        ID id = ID.Parse(strArray1[index]);
                        Item x1 = x.Database.GetItem(ID.Parse(strArray1[index + 1]));
                        Item y1 = x.Database.GetItem(ID.Parse(strArray2[index + 1]));
                        num = this.GetComparer(id, x.Database).Compare(x1, y1);
                    }
                    else
                        num = 1;
                }
                else
                    num = this.GetComparer(parent.ID, x.Database, parent).Compare(x, y);
            }
            return num;
        }

        public bool Equals(Item x, Item y) => x.ID == y.ID;

        protected virtual IComparer<Item> GetComparer(ID id, Database database, Item item = null)
        {
            if (!this.Comparers.ContainsKey(id))
                this.Comparers[id] = ComparerFactory.GetComparer(item ?? database.GetItem(id));
            return this.Comparers[id];
        }

        public int GetHashCode(Item item) => item.ID.GetHashCode();
    }
}