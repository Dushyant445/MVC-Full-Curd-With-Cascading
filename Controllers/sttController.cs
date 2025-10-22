using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Cascading01.Models;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace MVC_Cascading01.Controllers
{
    public class sttController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=DUSHYANT\\SQLEXPRESS; Initial Catalog=mvccascascading; Integrated Security=True");
        public ActionResult stForm()
        {
            return View();
        }
        public void INSERT(s obj)
        {
            if (obj.id == 0)
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("data_insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", obj.name);
                cmd.Parameters.AddWithValue("@age", obj.age);
                cmd.Parameters.AddWithValue("@country", obj.country);
                cmd.Parameters.AddWithValue("@state", obj.state);
                cmd.Parameters.AddWithValue("@city", obj.city);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            else {

                con.Open();
                SqlCommand cmd = new SqlCommand("data_update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", obj.id);
                cmd.Parameters.AddWithValue("@name", obj.name);
                cmd.Parameters.AddWithValue("@age", obj.age);
                cmd.Parameters.AddWithValue("@country", obj.country);
                cmd.Parameters.AddWithValue("@state", obj.state);
                cmd.Parameters.AddWithValue("@city", obj.city);
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }
       

        
        
        public JsonResult SHOW()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("data_show", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EDIT(s obj)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("data_edit", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", obj.id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DELETE(s obj)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("data_delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", obj.id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult COUNTRY()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("get_country", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult STATE(int A)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("get_state", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@countryid", A);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CITY(int A)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("get_city", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@stateid", A);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            string data = JsonConvert.SerializeObject(dt);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}