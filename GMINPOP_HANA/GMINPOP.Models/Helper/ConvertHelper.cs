#region DocumentInfomation
/*
 * Type			: Class
 * File			: ConvertHelper.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : 데이터 Converting을 지원하는 클래스
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2012
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;

namespace GMINPOP.Models.Helper
{
    public class ConvertHelper
    {
        
        /// <summary>
        /// List<T> 데이터를 DataTable로 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
		/// <returns></returns>
		#region DataTable ConvertTo<T>(IList<T> list)
		public static DataTable ConvertTo<T>(IList<T> list)
        {
            DataTable table = CreateTable<T>();
            Type entityType = typeof(T);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entityType);

            foreach (T item in list)
            {
                DataRow row = table.NewRow();

                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item);
                }

                table.Rows.Add(row);
            }

            return table;
        }
        #endregion
		        
        /// <summary>
        /// List<DataRow>데이터를 List<T>로 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="rows"></param>
		/// <returns></returns>
		#region IList<T> ConvertTo<T>(IList<DataRow> rows)
		public static IList<T> ConvertTo<T>(IList<DataRow> rows)
        {
            IList<T> list = null;

            if (rows != null)
            {
                list = new List<T>();

                foreach (DataRow row in rows)
                {
                    T item = CreateItem<T>(row);
                    list.Add(item);
                }
            }

            return list;
        }
        #endregion
		        
        /// <summary>
        /// DataTable 데이터를 List<T>형식으로 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="table"></param>
		/// <returns></returns>
		#region IList<T> ConvertTo<T>(DataTable table)
		public static IList<T> ConvertTo<T>(DataTable table)
        {
            if (table == null)
            {
                return null;
            }

            List<DataRow> rows = new List<DataRow>();

            foreach (DataRow row in table.Rows)
            {
                rows.Add(row);
            }

            return ConvertTo<T>(rows);
        }
        #endregion

        /// <summary>
        /// DataRow 데이터를 T형식으로 변환하여 반환한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row"></param>
		/// <returns></returns>
		#region T CreateItem<T>(DataRow row)
		public static T CreateItem<T>(DataRow row)
        {
            T obj = default(T);
            if (row != null)
            {
                obj = Activator.CreateInstance<T>();

                foreach (DataColumn column in row.Table.Columns)
                {
                    PropertyInfo prop = obj.GetType().GetProperty(column.ColumnName);
                    try
                    {
                        object value = row[column.ColumnName];
                        prop.SetValue(obj, value, null);
                    }
                    catch
                    {
                        // You can log something here
                        throw;
                    }
                }
            }

            return obj;
        }
        #endregion
		        
        /// <summary>
        /// T형식의 데이터를 DataTable을 생성한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
		/// <returns></returns>
		#region DataTable CreateTable<T>()
		public static DataTable CreateTable<T>()
        {
            Type entityType = typeof(T);
            DataTable table = new DataTable(entityType.Name);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entityType);

            foreach (PropertyDescriptor prop in properties)
            {
                table.Columns.Add(prop.Name, prop.PropertyType);
            }

            return table;
        }
        #endregion
		        
        /// <summary>
        /// Array 변수를 받아서 T형식 배열로 반환한다.
        /// </summary>
        /// <typeparam name="T">반환할 클래스 객체의 형식</typeparam>
        /// <param name="arr">배열변수</param>
		/// <returns>T의 배열</returns>
		#region T[] ConvertTo<T>(Array arr)
		public static T[] ConvertTo<T>(Array arr)
        {
            T[] ret = new T[arr.Length];
            TypeConverter tc = TypeDescriptor.GetConverter(typeof(T));
            if (tc.CanConvertFrom(arr.GetValue(0).GetType()))
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    ret[i] = (T)tc.ConvertFrom(arr.GetValue(i));
                }
            }
            else
            {
                tc = TypeDescriptor.GetConverter(arr.GetValue(0).GetType());
                if (tc.CanConvertTo(typeof(T)))
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        ret[i] = (T)tc.ConvertTo(arr.GetValue(i), typeof(T));
                    }
                }
                else
                {
                    throw new NotSupportedException();
                }
            }
            return ret;
        }
        #endregion

		/// <summary>
		/// 데이터테이블 파라미터를 받아서 List<DataParam>형식으로 변환하여 반환
		/// </summary>
		/// <param name="data">변환대상 DataTable</param>
		/// <returns>반환할 List<DataParam> 객체</returns>
        #region DataTable To List<DataParam>
        public static List<DataParam> DataTableToDataParam(DataTable data)
        {
            if (data == null)
                return null;

            List<DataParam> list = new List<DataParam>();
            foreach (DataRow dr in data.Rows)
            {
                DataParam param = new DataParam();
                foreach (DataColumn col in data.Columns)
                {
                    param.Add(col.ColumnName, dr[col.ColumnName]);
                }
                list.Add(param);
            }
            return list;
        }
        #endregion

		/// <summary>
		/// List<DataParam>객체와 테이블명을 전달받아서 DataTable로 반환함
		/// </summary>
		/// <param name="list">변환대상 List<DataParam>객체</param>
		/// <param name="tableName">데이터테이블명</param>
		/// <returns>변환한 데이터테이블</returns>
        #region List<DataParam> To DataTable
        public static DataTable DataParamToDataTable(List<DataParam> list, string tableName)
        {
			if (list == null || list.Count == 0)
				return null;

            DataTable data = new DataTable();

            //컬럼생성
            foreach (var key in list[0].Keys)
                data.Columns.Add(key);

            //데이터생성
            foreach (DataParam p in list)
            {
                DataRow dr = data.NewRow();
                foreach (var col in p)
                {
                    dr[col.Key] = col.Value;
                }
                data.Rows.Add(dr);
            }

            if (!String.IsNullOrEmpty(tableName))
                data.TableName = tableName;

            return data;
        }
        #endregion
    }
}
