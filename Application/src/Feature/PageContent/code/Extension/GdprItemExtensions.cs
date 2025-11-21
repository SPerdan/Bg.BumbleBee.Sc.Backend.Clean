using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BG.Feature.PageContent.Models.SitecoreForms;

namespace BG.Feature.PageContent.Extension
{
    public static class GdprItemExtensions
    {
        public static GdprDynamicsModel GetRegisterInterestSerializableModel(
            this GdprFormValues gdprFomValues)
        {

            var model = new GdprDynamicsModel();
            if (gdprFomValues == null)
            {
                return model;
            }

           
            model.Email = gdprFomValues.EmailAddress;
           if (!string.IsNullOrWhiteSpace(gdprFomValues.ContactTypeList))
            {
                model.GdprEmail = gdprFomValues.ContactTypeList.ToLower().Contains("email");
                model.GdprPhone = gdprFomValues.ContactTypeList.ToLower().Contains("phone");
                model.GdprText = gdprFomValues.ContactTypeList.ToLower().Contains("text");
                model.GdprPost = gdprFomValues.ContactTypeList.ToLower().Contains("post");
            }
            else
            {
                model.GdprEmail = false;
                model.GdprPhone = false;
                model.GdprText = false;
                model.GdprPost = false;
            }

            
            model.GdprpPptcDate = DateTime.Now.ToString("MMM/dd/yyyy");

            return model;
        }
    }
}