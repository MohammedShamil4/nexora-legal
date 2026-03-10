using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace nexora.users
{
    public partial class userreportingdata : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SL_NO"] == null)
            {
                Response.Write("SL_NO missing in session");
                return;
            }

            if (!IsPostBack)
            {
                LoadReport();
            }
        }

        private void LoadReport()
        {
            string flNo = Session["SL_NO"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();

                // 1️⃣ Get dynamic column names
                DataTable dtCols = new DataTable();

                string colSql = @"
                    SELECT RPD.COLUMN_NAME
                    FROM NEXORA_LEGAL_PAPERS_DATATYPE LPD
                    JOIN NEXORA_REPORT_PAPER_DATATYPE RPD
                        ON LPD.DATATYPE_NO = RPD.SL_NO
                    WHERE LPD.FL_NO = :FL_NO
                    ORDER BY LPD.ORDER_NO";

                using (OracleDataAdapter daCols = new OracleDataAdapter(colSql, con))
                {
                    daCols.SelectCommand.Parameters.Add(":FL_NO", flNo);
                    daCols.Fill(dtCols);
                }

                // 2️⃣ Get data
                DataTable dtData = new DataTable();

                string dataSql = @"
                    SELECT DOCUMENT_DTL, COL_NAME, DATAS
                    FROM NEXORA_LEGAL_PAPERS_DATA
                    WHERE FL_TYPE = :FL_NO
                    ORDER BY DOCUMENT_DTL";

                using (OracleDataAdapter daData = new OracleDataAdapter(dataSql, con))
                {
                    daData.SelectCommand.Parameters.Add(":FL_NO", flNo);
                    daData.Fill(dtData);
                }

                // 3️⃣ Build result table: columns = DOCUMENT_DTL + dynamic columns
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("DOCUMENT_DTL");

                foreach (DataRow r in dtCols.Rows)
                {
                    string colName = r["COLUMN_NAME"].ToString();
                    if (!dtResult.Columns.Contains(colName))
                        dtResult.Columns.Add(colName);
                }

                // 4️⃣ Populate rows (pivot COL_NAME/DATAS by DOCUMENT_DTL)
                DataView view = new DataView(dtData);
                DataTable dtDocs = view.ToTable(true, "DOCUMENT_DTL");

                foreach (DataRow doc in dtDocs.Rows)
                {
                    string docId = doc["DOCUMENT_DTL"].ToString();
                    DataRow newRow = dtResult.NewRow();
                    newRow["DOCUMENT_DTL"] = docId;

                    // Select all rows for this DOCUMENT_DTL
                    foreach (DataRow d in dtData.Select($"DOCUMENT_DTL = '{docId.Replace("'", "''")}'"))
                    {
                        string colName = d["COL_NAME"].ToString();
                        if (dtResult.Columns.Contains(colName))
                            newRow[colName] = d["DATAS"];
                    }

                    dtResult.Rows.Add(newRow);
                }

                gv.DataSource = dtResult;
                gv.DataBind();
            }
        }

        // 5️⃣ RowDataBound: convert *_UPLOAD columns into Download links
        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            GridView grid = (GridView)sender;
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv == null)
                return;

            DataTable table = drv.Row.Table;

            // Count TemplateFields at the left (if you have any like Action/Edit columns)
            int templateFieldCount = 0;
            foreach (DataControlField field in grid.Columns)
            {
                if (field is TemplateField)
                    templateFieldCount++;
                else
                    break; // assume all TemplateFields are at the beginning
            }

            // Loop through the underlying data columns
            for (int colIndex = 0; colIndex < table.Columns.Count; colIndex++)
            {
                string columnName = table.Columns[colIndex].ColumnName;

                // Only handle columns ending in "_UPLOAD"
                if (!columnName.ToUpper().EndsWith("_UPLOAD"))
                    continue;

                // Map data column index to actual cell index in the GridView row
                int cellIndex = templateFieldCount + colIndex;
                if (cellIndex >= e.Row.Cells.Count)
                    continue;

                TableCell cell = e.Row.Cells[cellIndex];

                string filePath = Convert.ToString(drv[columnName])?.Trim();
                if (string.IsNullOrEmpty(filePath))
                    continue;

                // Normalize/resolve URL
                string url = filePath;
                if (url.StartsWith("~"))
                {
                    url = ResolveUrl(url); // app-relative
                }
                else if (!url.StartsWith("/") &&
                         !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    // relative path like "media/file/..." => make app-relative
                    url = ResolveUrl("~/" + url.TrimStart('/'));
                }

                HyperLink lnk = new HyperLink
                {
                    Text = "Download",
                    NavigateUrl = url,
                    Target = "_blank",
                    CssClass = "btn-download" // style in CSS if you want
                };

                cell.Controls.Clear();
                cell.Controls.Add(lnk);
            }
        }
    }
}