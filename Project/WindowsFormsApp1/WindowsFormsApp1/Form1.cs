using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Test DB Connection
            string error;
            if (DatabaseHelper.TestConnection(out error))
            {
                lblDbStatus.Text = "● Database: Connected (SQLEXPRESS - RPApartmentDB)";
                lblDbStatus.ForeColor = Color.LightGreen;
            }
            else
            {
                lblDbStatus.Text = "● Database: Error Connecting";
                lblDbStatus.ForeColor = Color.Salmon;
                MessageBox.Show("ไม่สามารถเชื่อมต่อฐานข้อมูลได้:\n" + error + "\nกรุณาตรวจสอบ SQL Server Express", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Defaults
            cboRoomIsVacant.SelectedIndex = 0;
            cboFilterRoomStatus.SelectedIndex = 0;
            cboInstallmentMonth.SelectedIndex = 0;

            // Load initial data
            RefreshAllData();
        }

        private void TabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDropdowns();
        }

        private void RefreshAllData()
        {
            RefreshDropdowns();
            LoadRooms();
            LoadFacilityTypes();
            LoadFacilities();
            LoadUsers();
            LoadRentals();
            LoadPayments();
            LoadHistory();
        }

        private void RefreshDropdowns()
        {
            try
            {
                // 1. Facility Types for cboFacilityType
                DataTable dtTypes = DatabaseHelper.ExecuteQuery("SELECT TypeID, TypeName FROM FACILITY_TYPE ORDER BY TypeID");
                cboFacilityType.DataSource = dtTypes;
                cboFacilityType.DisplayMember = "TypeName";
                cboFacilityType.ValueMember = "TypeID";

                // 2. Rooms for cboFacilityRoom
                DataTable dtRoomsForFacility = DatabaseHelper.ExecuteQuery("SELECT RoomNo, RoomNo + N' (ชั้น ' + CAST([Floor] AS NVARCHAR) + N')' AS DisplayRoom FROM ROOM ORDER BY RoomNo");
                DataRow emptyRow = dtRoomsForFacility.NewRow();
                emptyRow["RoomNo"] = DBNull.Value;
                emptyRow["DisplayRoom"] = "(ยังไม่ระบุห้อง / ส่วนกลาง)";
                dtRoomsForFacility.Rows.InsertAt(emptyRow, 0);
                cboFacilityRoom.DataSource = dtRoomsForFacility;
                cboFacilityRoom.DisplayMember = "DisplayRoom";
                cboFacilityRoom.ValueMember = "RoomNo";

                // 3. Search Facility Room filter
                DataTable dtRoomsForSearch = DatabaseHelper.ExecuteQuery("SELECT DISTINCT RoomNo FROM ROOM ORDER BY RoomNo");
                cboSearchFacilityRoom.Items.Clear();
                cboSearchFacilityRoom.Items.Add("ทุกห้อง");
                foreach (DataRow r in dtRoomsForSearch.Rows)
                {
                    cboSearchFacilityRoom.Items.Add(r["RoomNo"].ToString());
                }
                cboSearchFacilityRoom.SelectedIndex = 0;

                // 4. Rooms for Rental
                DataTable dtRoomsForRental = DatabaseHelper.ExecuteQuery("SELECT RoomNo, RoomNo + N' (ชั้น ' + CAST([Floor] AS NVARCHAR) + N')' AS DisplayRoom FROM ROOM ORDER BY RoomNo");
                cboRentalRoom.DataSource = dtRoomsForRental;
                cboRentalRoom.DisplayMember = "DisplayRoom";
                cboRentalRoom.ValueMember = "RoomNo";

                // 5. Users for Rental
                DataTable dtUsers = DatabaseHelper.ExecuteQuery("SELECT UserID, UserID + N' - ' + FirstName + N' ' + LastName AS DisplayUser FROM [USER] ORDER BY UserID");
                cboRentalUser.DataSource = dtUsers;
                cboRentalUser.DisplayMember = "DisplayUser";
                cboRentalUser.ValueMember = "UserID";

                // 6. Rentals for Payment
                DataTable dtRentals = DatabaseHelper.ExecuteQuery(
                    @"SELECT R.RentalID, 
                             R.RentalID + N' [ห้อง ' + R.RoomNo + N' - ' + U.FirstName + N' ' + U.LastName + N']' AS DisplayRental
                      FROM RENTAL R 
                      LEFT JOIN [USER] U ON R.UserID = U.UserID 
                      ORDER BY R.RentalID");
                cboPaymentRental.DataSource = dtRentals;
                cboPaymentRental.DisplayMember = "DisplayRental";
                cboPaymentRental.ValueMember = "RentalID";
            }
            catch (Exception ex)
            {
                // Silently handle dropdown populate errors if db is not ready
                Console.WriteLine("Error refreshing dropdowns: " + ex.Message);
            }
        }

        #region ==================== 1. ข้อมูลห้องพัก (ROOM) & ข้อ 8 ค้นหาตามสถานะ ====================

        private void LoadRooms(string statusFilter = null)
        {
            try
            {
                string sql = @"SELECT RoomNo AS [หมายเลขห้อง], 
                                      [Floor] AS [ชั้น], 
                                      CASE WHEN IsVacant = 1 THEN N'ว่าง (Yes)' ELSE N'ไม่ว่าง (No)' END AS [สถานะห้องพัก],
                                      IsVacant
                               FROM ROOM ";
                SqlParameter[] prms = null;

                if (statusFilter == "ว่าง (Vacant)")
                {
                    sql += "WHERE IsVacant = 1 ";
                }
                else if (statusFilter == "ห้องไม่ว่าง (Occupied)")
                {
                    sql += "WHERE IsVacant = 0 ";
                }
                sql += "ORDER BY RoomNo";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);
                dgvRooms.DataSource = dt;
                if (dgvRooms.Columns["IsVacant"] != null)
                {
                    dgvRooms.Columns["IsVacant"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลห้องพัก: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoomAdd_Click(object sender, EventArgs e)
        {
            string roomNo = txtRoomNo.Text.Trim();
            if (string.IsNullOrEmpty(roomNo))
            {
                MessageBox.Show("กรุณากรอกหมายเลขห้องพัก", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomNo.Focus();
                return;
            }

            try
            {
                // Check duplicate
                object exists = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM ROOM WHERE RoomNo = @RoomNo",
                    new[] { new SqlParameter("@RoomNo", roomNo) });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("หมายเลขห้องนี้มีอยู่ในระบบแล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int floor = (int)numRoomFloor.Value;
                bool isVacant = cboRoomIsVacant.SelectedIndex == 0;

                string sql = "INSERT INTO ROOM (RoomNo, [Floor], IsVacant) VALUES (@RoomNo, @Floor, @IsVacant)";
                SqlParameter[] prms = {
                    new SqlParameter("@RoomNo", roomNo),
                    new SqlParameter("@Floor", floor),
                    new SqlParameter("@IsVacant", isVacant ? 1 : 0)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("เพิ่มข้อมูลห้องพักเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnRoomClear_Click(null, null);
                LoadRooms();
                RefreshDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเพิ่มข้อมูลห้องพักได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoomUpdate_Click(object sender, EventArgs e)
        {
            string roomNo = txtRoomNo.Text.Trim();
            if (string.IsNullOrEmpty(roomNo))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุหมายเลขห้องที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int floor = (int)numRoomFloor.Value;
                bool isVacant = cboRoomIsVacant.SelectedIndex == 0;

                string sql = "UPDATE ROOM SET [Floor] = @Floor, IsVacant = @IsVacant WHERE RoomNo = @RoomNo";
                SqlParameter[] prms = {
                    new SqlParameter("@Floor", floor),
                    new SqlParameter("@IsVacant", isVacant ? 1 : 0),
                    new SqlParameter("@RoomNo", roomNo)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    MessageBox.Show("แก้ไขข้อมูลห้องพักเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    RefreshDropdowns();
                }
                else
                {
                    MessageBox.Show("ไม่พบหมายเลขห้องที่ระบุในระบบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขข้อมูลห้องพักได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoomDelete_Click(object sender, EventArgs e)
        {
            string roomNo = txtRoomNo.Text.Trim();
            if (string.IsNullOrEmpty(roomNo))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุหมายเลขห้องที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบห้อง " + roomNo + " หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM ROOM WHERE RoomNo = @RoomNo";
                    SqlParameter[] prms = { new SqlParameter("@RoomNo", roomNo) };

                    DatabaseHelper.ExecuteNonQuery(sql, prms);
                    MessageBox.Show("ลบห้องพักเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnRoomClear_Click(null, null);
                    LoadRooms();
                    RefreshDropdowns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบห้องพักได้เนื่องจากมีข้อมูลที่เกี่ยวข้อง (เช่น สัญญาเช่า หรืออุปกรณ์ในห้อง):\n" + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRoomClear_Click(object sender, EventArgs e)
        {
            txtRoomNo.Clear();
            numRoomFloor.Value = 1;
            cboRoomIsVacant.SelectedIndex = 0;
            txtRoomNo.Focus();
        }

        private void DgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
                txtRoomNo.Text = row.Cells["หมายเลขห้อง"].Value.ToString();
                numRoomFloor.Value = Convert.ToDecimal(row.Cells["ชั้น"].Value);
                bool isVacant = Convert.ToBoolean(row.Cells["IsVacant"].Value);
                cboRoomIsVacant.SelectedIndex = isVacant ? 0 : 1;
            }
        }

        // ข้อ 8: ค้นหาห้องพักตามสถานะห้องว่าง (ว่าง/ไม่ว่าง)
        private void BtnSearchRooms_Click(object sender, EventArgs e)
        {
            string status = cboFilterRoomStatus.SelectedItem != null ? cboFilterRoomStatus.SelectedItem.ToString() : "ทั้งหมด";
            LoadRooms(status);
        }

        private void BtnShowAllRooms_Click(object sender, EventArgs e)
        {
            cboFilterRoomStatus.SelectedIndex = 0;
            LoadRooms();
        }

        #endregion

        #region ==================== 2. ประเภทสิ่งอำนวยความสะดวก (FACILITY_TYPE) ====================

        private void LoadFacilityTypes()
        {
            try
            {
                string sql = "SELECT TypeID AS [รหัสประเภท], TypeName AS [ชื่อประเภท], OtherDetails AS [ข้อมูลอื่นๆ] FROM FACILITY_TYPE ORDER BY TypeID";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                dgvFacilityTypes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดประเภทสิ่งอำนวยความสะดวก: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTypeAdd_Click(object sender, EventArgs e)
        {
            string typeId = txtTypeId.Text.Trim();
            string typeName = txtTypeName.Text.Trim();
            string details = txtTypeDetails.Text.Trim();

            if (string.IsNullOrEmpty(typeId) || string.IsNullOrEmpty(typeName))
            {
                MessageBox.Show("กรุณากรอกรหัสประเภทและชื่อประเภท", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object exists = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM FACILITY_TYPE WHERE TypeID = @TypeID",
                    new[] { new SqlParameter("@TypeID", typeId) });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("รหัสประเภทนี้มีอยู่ในระบบแล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = "INSERT INTO FACILITY_TYPE (TypeID, TypeName, OtherDetails) VALUES (@TypeID, @TypeName, @OtherDetails)";
                SqlParameter[] prms = {
                    new SqlParameter("@TypeID", typeId),
                    new SqlParameter("@TypeName", typeName),
                    new SqlParameter("@OtherDetails", string.IsNullOrEmpty(details) ? (object)DBNull.Value : details)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("เพิ่มประเภทสิ่งอำนวยความสะดวกเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnTypeClear_Click(null, null);
                LoadFacilityTypes();
                RefreshDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเพิ่มประเภทสิ่งอำนวยความสะดวกได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTypeUpdate_Click(object sender, EventArgs e)
        {
            string typeId = txtTypeId.Text.Trim();
            string typeName = txtTypeName.Text.Trim();
            string details = txtTypeDetails.Text.Trim();

            if (string.IsNullOrEmpty(typeId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสประเภทที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = "UPDATE FACILITY_TYPE SET TypeName = @TypeName, OtherDetails = @OtherDetails WHERE TypeID = @TypeID";
                SqlParameter[] prms = {
                    new SqlParameter("@TypeName", typeName),
                    new SqlParameter("@OtherDetails", string.IsNullOrEmpty(details) ? (object)DBNull.Value : details),
                    new SqlParameter("@TypeID", typeId)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    MessageBox.Show("แก้ไขประเภทสิ่งอำนวยความสะดวกเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFacilityTypes();
                    RefreshDropdowns();
                }
                else
                {
                    MessageBox.Show("ไม่พบรหัสประเภทที่ระบุ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTypeDelete_Click(object sender, EventArgs e)
        {
            string typeId = txtTypeId.Text.Trim();
            if (string.IsNullOrEmpty(typeId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสประเภทที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบประเภท " + typeId + " หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM FACILITY_TYPE WHERE TypeID = @TypeID";
                    SqlParameter[] prms = { new SqlParameter("@TypeID", typeId) };

                    DatabaseHelper.ExecuteNonQuery(sql, prms);
                    MessageBox.Show("ลบประเภทสิ่งอำนวยความสะดวกเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnTypeClear_Click(null, null);
                    LoadFacilityTypes();
                    RefreshDropdowns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบได้เนื่องจากมีอุปกรณ์ที่ผูกอยู่กับประเภทนี้:\n" + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTypeClear_Click(object sender, EventArgs e)
        {
            txtTypeId.Clear();
            txtTypeName.Clear();
            txtTypeDetails.Clear();
            txtTypeId.Focus();
        }

        private void DgvFacilityTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFacilityTypes.Rows[e.RowIndex];
                txtTypeId.Text = row.Cells["รหัสประเภท"].Value.ToString();
                txtTypeName.Text = row.Cells["ชื่อประเภท"].Value.ToString();
                txtTypeDetails.Text = row.Cells["ข้อมูลอื่นๆ"].Value != null ? row.Cells["ข้อมูลอื่นๆ"].Value.ToString() : "";
            }
        }

        #endregion

        #region ==================== 3. สิ่งอำนวยความสะดวกในห้องพัก (FACILITY) & ข้อ 7 ค้นหาตามห้อง ====================

        private void LoadFacilities(string roomFilter = null)
        {
            try
            {
                string sql = @"SELECT F.FacilityID AS [รหัสอุปกรณ์], 
                                      F.FacilityName AS [ชื่อสิ่งอำนวยความสะดวก], 
                                      F.Price AS [ราคา], 
                                      FT.TypeName AS [ประเภท], 
                                      ISNULL(F.RoomNo, N'-') AS [หมายเลขห้อง], 
                                      F.PurchaseDate AS [วันที่ซื้อ], 
                                      F.OtherDetails AS [ข้อมูลอื่นๆ], 
                                      F.Image AS [รูปภาพ],
                                      F.TypeID,
                                      F.RoomNo AS RawRoomNo
                               FROM FACILITY F
                               LEFT JOIN FACILITY_TYPE FT ON F.TypeID = FT.TypeID ";
                SqlParameter[] prms = null;

                if (!string.IsNullOrEmpty(roomFilter) && roomFilter != "ทุกห้อง")
                {
                    sql += "WHERE F.RoomNo = @RoomNo ";
                    prms = new[] { new SqlParameter("@RoomNo", roomFilter) };
                }
                sql += "ORDER BY F.FacilityID";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);
                dgvFacilities.DataSource = dt;
                if (dgvFacilities.Columns["TypeID"] != null) dgvFacilities.Columns["TypeID"].Visible = false;
                if (dgvFacilities.Columns["RawRoomNo"] != null) dgvFacilities.Columns["RawRoomNo"].Visible = false;
                if (dgvFacilities.Columns["รูปภาพ"] != null) dgvFacilities.Columns["รูปภาพ"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลอุปกรณ์: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFacilityAdd_Click(object sender, EventArgs e)
        {
            string id = txtFacilityId.Text.Trim();
            string name = txtFacilityName.Text.Trim();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("กรุณากรอกรหัสอุปกรณ์และชื่ออุปกรณ์", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboFacilityType.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกประเภทอุปกรณ์", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object exists = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM FACILITY WHERE FacilityID = @FacilityID",
                    new[] { new SqlParameter("@FacilityID", id) });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("รหัสอุปกรณ์นี้มีอยู่ในระบบแล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                object roomVal = cboFacilityRoom.SelectedValue;
                if (roomVal == null || roomVal == DBNull.Value || string.IsNullOrEmpty(roomVal.ToString()))
                {
                    roomVal = DBNull.Value;
                }

                string sql = @"INSERT INTO FACILITY (FacilityID, FacilityName, Price, [Image], PurchaseDate, OtherDetails, TypeID, RoomNo)
                               VALUES (@FacilityID, @FacilityName, @Price, @Image, @PurchaseDate, @OtherDetails, @TypeID, @RoomNo)";
                SqlParameter[] prms = {
                    new SqlParameter("@FacilityID", id),
                    new SqlParameter("@FacilityName", name),
                    new SqlParameter("@Price", numFacilityPrice.Value),
                    new SqlParameter("@Image", string.IsNullOrEmpty(txtFacilityImage.Text.Trim()) ? (object)DBNull.Value : txtFacilityImage.Text.Trim()),
                    new SqlParameter("@PurchaseDate", dtpFacilityPurchaseDate.Value.Date),
                    new SqlParameter("@OtherDetails", string.IsNullOrEmpty(txtFacilityDetails.Text.Trim()) ? (object)DBNull.Value : txtFacilityDetails.Text.Trim()),
                    new SqlParameter("@TypeID", cboFacilityType.SelectedValue.ToString()),
                    new SqlParameter("@RoomNo", roomVal)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("เพิ่มข้อมูลสิ่งอำนวยความสะดวกเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnFacilityClear_Click(null, null);
                LoadFacilities();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเพิ่มข้อมูลได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFacilityUpdate_Click(object sender, EventArgs e)
        {
            string id = txtFacilityId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสอุปกรณ์ที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object roomVal = cboFacilityRoom.SelectedValue;
                if (roomVal == null || roomVal == DBNull.Value || string.IsNullOrEmpty(roomVal.ToString()))
                {
                    roomVal = DBNull.Value;
                }

                string sql = @"UPDATE FACILITY 
                               SET FacilityName = @FacilityName, 
                                   Price = @Price, 
                                   [Image] = @Image, 
                                   PurchaseDate = @PurchaseDate, 
                                   OtherDetails = @OtherDetails, 
                                   TypeID = @TypeID, 
                                   RoomNo = @RoomNo 
                               WHERE FacilityID = @FacilityID";
                SqlParameter[] prms = {
                    new SqlParameter("@FacilityName", txtFacilityName.Text.Trim()),
                    new SqlParameter("@Price", numFacilityPrice.Value),
                    new SqlParameter("@Image", string.IsNullOrEmpty(txtFacilityImage.Text.Trim()) ? (object)DBNull.Value : txtFacilityImage.Text.Trim()),
                    new SqlParameter("@PurchaseDate", dtpFacilityPurchaseDate.Value.Date),
                    new SqlParameter("@OtherDetails", string.IsNullOrEmpty(txtFacilityDetails.Text.Trim()) ? (object)DBNull.Value : txtFacilityDetails.Text.Trim()),
                    new SqlParameter("@TypeID", cboFacilityType.SelectedValue != null ? cboFacilityType.SelectedValue.ToString() : ""),
                    new SqlParameter("@RoomNo", roomVal),
                    new SqlParameter("@FacilityID", id)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    MessageBox.Show("แก้ไขข้อมูลสิ่งอำนวยความสะดวกเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFacilities();
                }
                else
                {
                    MessageBox.Show("ไม่พบรหัสอุปกรณ์ที่ระบุ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFacilityDelete_Click(object sender, EventArgs e)
        {
            string id = txtFacilityId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสอุปกรณ์ที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบอุปกรณ์ " + id + " หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM FACILITY WHERE FacilityID = @FacilityID";
                    DatabaseHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@FacilityID", id) });
                    MessageBox.Show("ลบอุปกรณ์เรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnFacilityClear_Click(null, null);
                    LoadFacilities();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnFacilityClear_Click(object sender, EventArgs e)
        {
            txtFacilityId.Clear();
            txtFacilityName.Clear();
            numFacilityPrice.Value = 0;
            if (cboFacilityType.Items.Count > 0) cboFacilityType.SelectedIndex = 0;
            if (cboFacilityRoom.Items.Count > 0) cboFacilityRoom.SelectedIndex = 0;
            dtpFacilityPurchaseDate.Value = DateTime.Today;
            txtFacilityImage.Clear();
            txtFacilityDetails.Clear();
            if (picFacilityImage.Image != null)
            {
                picFacilityImage.Image.Dispose();
                picFacilityImage.Image = null;
            }
            txtFacilityId.Focus();
        }

        private void BtnBrowseFacilityImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFacilityImage.Text = ofd.FileName;
                    ShowImageSafe(picFacilityImage, ofd.FileName);
                }
            }
        }

        private void DgvFacilities_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFacilities.Rows[e.RowIndex];
                txtFacilityId.Text = row.Cells["รหัสอุปกรณ์"].Value.ToString();
                txtFacilityName.Text = row.Cells["ชื่อสิ่งอำนวยความสะดวก"].Value.ToString();
                numFacilityPrice.Value = Convert.ToDecimal(row.Cells["ราคา"].Value);

                if (row.Cells["TypeID"].Value != null)
                {
                    cboFacilityType.SelectedValue = row.Cells["TypeID"].Value.ToString();
                }

                object roomVal = row.Cells["RawRoomNo"].Value;
                if (roomVal != null && roomVal != DBNull.Value && !string.IsNullOrEmpty(roomVal.ToString()))
                {
                    cboFacilityRoom.SelectedValue = roomVal.ToString();
                }
                else
                {
                    cboFacilityRoom.SelectedIndex = 0;
                }

                if (row.Cells["วันที่ซื้อ"].Value != null && row.Cells["วันที่ซื้อ"].Value != DBNull.Value)
                {
                    dtpFacilityPurchaseDate.Value = Convert.ToDateTime(row.Cells["วันที่ซื้อ"].Value);
                }

                txtFacilityDetails.Text = row.Cells["ข้อมูลอื่นๆ"].Value != null ? row.Cells["ข้อมูลอื่นๆ"].Value.ToString() : "";
                string imgPath = row.Cells["รูปภาพ"].Value != null ? row.Cells["รูปภาพ"].Value.ToString() : "";
                txtFacilityImage.Text = imgPath;
                ShowImageSafe(picFacilityImage, imgPath);
            }
        }

        // ข้อ 7: ค้นหาข้อมูลสิ่งอำนวยความสะดวกในห้องพักโดยค้นจากหมายเลขห้อง
        private void BtnSearchFacilities_Click(object sender, EventArgs e)
        {
            string room = cboSearchFacilityRoom.SelectedItem != null ? cboSearchFacilityRoom.SelectedItem.ToString() : "";
            LoadFacilities(room);
        }

        private void BtnShowAllFacilities_Click(object sender, EventArgs e)
        {
            cboSearchFacilityRoom.SelectedIndex = 0;
            LoadFacilities();
        }

        #endregion

        #region ==================== 4. ข้อมูลผู้เช่า (USER) & ข้อ 9 ค้นหาตามชื่อผู้เช่า ====================

        private void LoadUsers(string nameSearch = null)
        {
            try
            {
                string sql = @"SELECT UserID AS [รหัสผู้เช่า], 
                                      FirstName AS [ชื่อ], 
                                      LastName AS [นามสกุล], 
                                      CitizenID AS [เลขบัตรประชาชน], 
                                      Phone AS [เบอร์โทรศัพท์], 
                                      Address AS [ที่อยู่], 
                                      RegisterDate AS [วันที่สมัคร], 
                                      ProfileImage AS [รูปถ่าย]
                               FROM [USER] ";
                SqlParameter[] prms = null;

                if (!string.IsNullOrEmpty(nameSearch))
                {
                    sql += "WHERE FirstName LIKE @Search OR LastName LIKE @Search ";
                    prms = new[] { new SqlParameter("@Search", "%" + nameSearch.Trim() + "%") };
                }
                sql += "ORDER BY UserID";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);
                dgvUsers.DataSource = dt;
                if (dgvUsers.Columns["รูปถ่าย"] != null) dgvUsers.Columns["รูปถ่าย"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลผู้เช่า: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUserAdd_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            string fname = txtFirstName.Text.Trim();
            string lname = txtLastName.Text.Trim();
            string citizenId = txtCitizenId.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(lname))
            {
                MessageBox.Show("กรุณากรอกรหัสผู้เช่า, ชื่อ และนามสกุล", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object exists = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM [USER] WHERE UserID = @UserID",
                    new[] { new SqlParameter("@UserID", userId) });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("รหัสผู้เช่านี้มีอยู่ในระบบแล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = @"INSERT INTO [USER] (UserID, FirstName, LastName, CitizenID, Phone, Address, ProfileImage, RegisterDate)
                               VALUES (@UserID, @FirstName, @LastName, @CitizenID, @Phone, @Address, @ProfileImage, @RegisterDate)";
                SqlParameter[] prms = {
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@FirstName", fname),
                    new SqlParameter("@LastName", lname),
                    new SqlParameter("@CitizenID", citizenId),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@ProfileImage", string.IsNullOrEmpty(txtProfileImage.Text.Trim()) ? (object)DBNull.Value : txtProfileImage.Text.Trim()),
                    new SqlParameter("@RegisterDate", dtpRegisterDate.Value.Date)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("เพิ่มข้อมูลผู้เช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnUserClear_Click(null, null);
                LoadUsers();
                RefreshDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเพิ่มผู้เช่าได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUserUpdate_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            if (string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสผู้เช่าที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"UPDATE [USER] 
                               SET FirstName = @FirstName, 
                                   LastName = @LastName, 
                                   CitizenID = @CitizenID, 
                                   Phone = @Phone, 
                                   Address = @Address, 
                                   ProfileImage = @ProfileImage, 
                                   RegisterDate = @RegisterDate 
                               WHERE UserID = @UserID";
                SqlParameter[] prms = {
                    new SqlParameter("@FirstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@LastName", txtLastName.Text.Trim()),
                    new SqlParameter("@CitizenID", txtCitizenId.Text.Trim()),
                    new SqlParameter("@Phone", txtPhone.Text.Trim()),
                    new SqlParameter("@Address", txtAddress.Text.Trim()),
                    new SqlParameter("@ProfileImage", string.IsNullOrEmpty(txtProfileImage.Text.Trim()) ? (object)DBNull.Value : txtProfileImage.Text.Trim()),
                    new SqlParameter("@RegisterDate", dtpRegisterDate.Value.Date),
                    new SqlParameter("@UserID", userId)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    MessageBox.Show("แก้ไขข้อมูลผู้เช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    RefreshDropdowns();
                }
                else
                {
                    MessageBox.Show("ไม่พบรหัสผู้เช่าที่ระบุ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUserDelete_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            if (string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสผู้เช่าที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบผู้เช่า " + userId + " หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM [USER] WHERE UserID = @UserID";
                    DatabaseHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@UserID", userId) });
                    MessageBox.Show("ลบข้อมูลผู้เช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnUserClear_Click(null, null);
                    LoadUsers();
                    RefreshDropdowns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบได้เนื่องจากมีข้อมูลสัญญาเช่าที่เกี่ยวข้อง:\n" + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUserClear_Click(object sender, EventArgs e)
        {
            txtUserId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtCitizenId.Clear();
            txtPhone.Clear();
            dtpRegisterDate.Value = DateTime.Today;
            txtAddress.Clear();
            txtProfileImage.Clear();
            if (picProfileImage.Image != null)
            {
                picProfileImage.Image.Dispose();
                picProfileImage.Image = null;
            }
            txtUserId.Focus();
        }

        private void BtnBrowseProfileImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtProfileImage.Text = ofd.FileName;
                    ShowImageSafe(picProfileImage, ofd.FileName);
                }
            }
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUserId.Text = row.Cells["รหัสผู้เช่า"].Value.ToString();
                txtFirstName.Text = row.Cells["ชื่อ"].Value.ToString();
                txtLastName.Text = row.Cells["นามสกุล"].Value.ToString();
                txtCitizenId.Text = row.Cells["เลขบัตรประชาชน"].Value.ToString();
                txtPhone.Text = row.Cells["เบอร์โทรศัพท์"].Value.ToString();
                txtAddress.Text = row.Cells["ที่อยู่"].Value.ToString();

                if (row.Cells["วันที่สมัคร"].Value != null && row.Cells["วันที่สมัคร"].Value != DBNull.Value)
                {
                    dtpRegisterDate.Value = Convert.ToDateTime(row.Cells["วันที่สมัคร"].Value);
                }

                string imgPath = row.Cells["รูปถ่าย"].Value != null ? row.Cells["รูปถ่าย"].Value.ToString() : "";
                txtProfileImage.Text = imgPath;
                ShowImageSafe(picProfileImage, imgPath);
            }
        }

        // ข้อ 9: ค้นหาผู้เช่าโดยค้นจากชื่อผู้เช่า
        private void BtnSearchUsers_Click(object sender, EventArgs e)
        {
            LoadUsers(txtSearchUserName.Text);
        }

        private void BtnShowAllUsers_Click(object sender, EventArgs e)
        {
            txtSearchUserName.Clear();
            LoadUsers();
        }

        #endregion

        #region ==================== 5. ข้อมูลการเช่าห้องพัก (RENTAL) ====================

        private void LoadRentals()
        {
            try
            {
                string sql = @"SELECT R.RentalID AS [รหัสการเช่า], 
                                      R.RoomNo AS [หมายเลขห้อง], 
                                      R.UserID AS [รหัสผู้เช่า], 
                                      U.FirstName + N' ' + U.LastName AS [ชื่อผู้เช่า], 
                                      R.StartDate AS [วันที่เริ่มเช่า], 
                                      R.EndDate AS [วันที่เลิกเช่า],
                                      CASE 
                                        WHEN R.EndDate IS NULL OR R.EndDate >= CAST(GETDATE() AS DATE) 
                                        THEN N'กำลังเช่าอยู่' 
                                        ELSE N'สิ้นสุดสัญญาแล้ว' 
                                      END AS [สถานะสัญญา]
                               FROM RENTAL R
                               LEFT JOIN [USER] U ON R.UserID = U.UserID
                               ORDER BY R.RentalID";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                dgvRentals.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลการเช่า: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRentalAdd_Click(object sender, EventArgs e)
        {
            string rentalId = txtRentalId.Text.Trim();
            if (string.IsNullOrEmpty(rentalId))
            {
                MessageBox.Show("กรุณากรอกรหัสการเช่า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboRentalRoom.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกห้องพัก", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboRentalUser.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกผู้เช่า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object exists = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM RENTAL WHERE RentalID = @RentalID",
                    new[] { new SqlParameter("@RentalID", rentalId) });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("รหัสการเช่านี้มีอยู่ในระบบแล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string roomNo = cboRentalRoom.SelectedValue.ToString();
                string userId = cboRentalUser.SelectedValue.ToString();
                DateTime startDate = dtpRentalStartDate.Value.Date;
                object endDate = chkRentalHasEndDate.Checked ? (object)dtpRentalEndDate.Value.Date : DBNull.Value;

                string sql = @"INSERT INTO RENTAL (RentalID, RoomNo, UserID, StartDate, EndDate)
                               VALUES (@RentalID, @RoomNo, @UserID, @StartDate, @EndDate)";
                SqlParameter[] prms = {
                    new SqlParameter("@RentalID", rentalId),
                    new SqlParameter("@RoomNo", roomNo),
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@EndDate", endDate)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);

                // If currently renting, set Room IsVacant = 0 (ไม่ว่าง)
                if (!chkRentalHasEndDate.Checked || dtpRentalEndDate.Value.Date >= DateTime.Today)
                {
                    DatabaseHelper.ExecuteNonQuery("UPDATE ROOM SET IsVacant = 0 WHERE RoomNo = @RoomNo",
                        new[] { new SqlParameter("@RoomNo", roomNo) });
                }

                MessageBox.Show("บันทึกข้อมูลการเช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnRentalClear_Click(null, null);
                LoadRentals();
                LoadRooms();
                RefreshDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถเพิ่มข้อมูลการเช่าได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRentalUpdate_Click(object sender, EventArgs e)
        {
            string rentalId = txtRentalId.Text.Trim();
            if (string.IsNullOrEmpty(rentalId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสการเช่าที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string roomNo = cboRentalRoom.SelectedValue.ToString();
                string userId = cboRentalUser.SelectedValue.ToString();
                DateTime startDate = dtpRentalStartDate.Value.Date;
                object endDate = chkRentalHasEndDate.Checked ? (object)dtpRentalEndDate.Value.Date : DBNull.Value;

                string sql = @"UPDATE RENTAL 
                               SET RoomNo = @RoomNo, 
                                   UserID = @UserID, 
                                   StartDate = @StartDate, 
                                   EndDate = @EndDate 
                               WHERE RentalID = @RentalID";
                SqlParameter[] prms = {
                    new SqlParameter("@RoomNo", roomNo),
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@EndDate", endDate),
                    new SqlParameter("@RentalID", rentalId)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    // Update room vacancy status
                    if (chkRentalHasEndDate.Checked && dtpRentalEndDate.Value.Date < DateTime.Today)
                    {
                        DatabaseHelper.ExecuteNonQuery("UPDATE ROOM SET IsVacant = 1 WHERE RoomNo = @RoomNo",
                            new[] { new SqlParameter("@RoomNo", roomNo) });
                    }

                    MessageBox.Show("แก้ไขข้อมูลการเช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRentals();
                    LoadRooms();
                    RefreshDropdowns();
                }
                else
                {
                    MessageBox.Show("ไม่พบรหัสการเช่าที่ระบุ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขข้อมูลการเช่าได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRentalDelete_Click(object sender, EventArgs e)
        {
            string rentalId = txtRentalId.Text.Trim();
            if (string.IsNullOrEmpty(rentalId))
            {
                MessageBox.Show("กรุณาเลือกหรือระบุรหัสการเช่าที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบสัญญาการเช่า " + rentalId + " หรือไม่?\n(ข้อมูลการชำระเงินของสัญญานี้จะถูกลบไปด้วย)", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM RENTAL WHERE RentalID = @RentalID";
                    DatabaseHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@RentalID", rentalId) });
                    MessageBox.Show("ลบสัญญาการเช่าเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnRentalClear_Click(null, null);
                    LoadRentals();
                    LoadPayments();
                    RefreshDropdowns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRentalClear_Click(object sender, EventArgs e)
        {
            txtRentalId.Clear();
            if (cboRentalRoom.Items.Count > 0) cboRentalRoom.SelectedIndex = 0;
            if (cboRentalUser.Items.Count > 0) cboRentalUser.SelectedIndex = 0;
            dtpRentalStartDate.Value = DateTime.Today;
            chkRentalHasEndDate.Checked = false;
            dtpRentalEndDate.Value = DateTime.Today;
            txtRentalId.Focus();
        }

        private void ChkRentalHasEndDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpRentalEndDate.Enabled = chkRentalHasEndDate.Checked;
        }

        private void DgvRentals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRentals.Rows[e.RowIndex];
                txtRentalId.Text = row.Cells["รหัสการเช่า"].Value.ToString();
                cboRentalRoom.SelectedValue = row.Cells["หมายเลขห้อง"].Value.ToString();
                cboRentalUser.SelectedValue = row.Cells["รหัสผู้เช่า"].Value.ToString();

                if (row.Cells["วันที่เริ่มเช่า"].Value != null && row.Cells["วันที่เริ่มเช่า"].Value != DBNull.Value)
                {
                    dtpRentalStartDate.Value = Convert.ToDateTime(row.Cells["วันที่เริ่มเช่า"].Value);
                }

                if (row.Cells["วันที่เลิกเช่า"].Value != null && row.Cells["วันที่เลิกเช่า"].Value != DBNull.Value)
                {
                    chkRentalHasEndDate.Checked = true;
                    dtpRentalEndDate.Value = Convert.ToDateTime(row.Cells["วันที่เลิกเช่า"].Value);
                }
                else
                {
                    chkRentalHasEndDate.Checked = false;
                    dtpRentalEndDate.Value = DateTime.Today;
                }
            }
        }

        #endregion

        #region ==================== 6. ข้อมูลการชำระค่าเช่าห้อง (RENTAL_PAYMENT) ====================

        private void LoadPayments()
        {
            try
            {
                string sql = @"SELECT P.RentalID AS [รหัสการเช่า], 
                                      P.InstallmentNo AS [งวดที่], 
                                      P.InstallmentMonth AS [งวดเดือน], 
                                      P.PaymentYear AS [วันที่ชำระ], 
                                      P.AmountPaid AS [จำนวนเงิน (บาท)], 
                                      R.RoomNo AS [ห้องพัก], 
                                      U.FirstName + N' ' + U.LastName AS [ผู้เช่า]
                               FROM RENTAL_PAYMENT P
                               LEFT JOIN RENTAL R ON P.RentalID = R.RentalID
                               LEFT JOIN [USER] U ON R.UserID = U.UserID
                               ORDER BY P.RentalID, P.InstallmentNo";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                dgvPayments.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลการชำระเงิน: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPaymentAdd_Click(object sender, EventArgs e)
        {
            if (cboPaymentRental.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกสัญญาการเช่า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rentalId = cboPaymentRental.SelectedValue.ToString();
            int installmentNo = (int)numInstallmentNo.Value;
            int month = cboInstallmentMonth.SelectedIndex + 1;
            DateTime payDate = dtpPaymentYear.Value.Date;
            decimal amount = numAmountPaid.Value;

            try
            {
                // Check PK (RentalID, InstallmentNo)
                object exists = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM RENTAL_PAYMENT WHERE RentalID = @RentalID AND InstallmentNo = @InstallmentNo",
                    new[] {
                        new SqlParameter("@RentalID", rentalId),
                        new SqlParameter("@InstallmentNo", installmentNo)
                    });
                if (Convert.ToInt32(exists) > 0)
                {
                    MessageBox.Show("สัญญาการเช่านี้มีข้อมูลงวดที่ " + installmentNo + " อยู่แล้ว", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = @"INSERT INTO RENTAL_PAYMENT (RentalID, InstallmentNo, InstallmentMonth, PaymentYear, AmountPaid)
                               VALUES (@RentalID, @InstallmentNo, @InstallmentMonth, @PaymentYear, @AmountPaid)";
                SqlParameter[] prms = {
                    new SqlParameter("@RentalID", rentalId),
                    new SqlParameter("@InstallmentNo", installmentNo),
                    new SqlParameter("@InstallmentMonth", month),
                    new SqlParameter("@PaymentYear", payDate),
                    new SqlParameter("@AmountPaid", amount)
                };

                DatabaseHelper.ExecuteNonQuery(sql, prms);
                MessageBox.Show("บันทึกการชำระเงินเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnPaymentClear_Click(null, null);
                LoadPayments();
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถบันทึกการชำระเงินได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPaymentUpdate_Click(object sender, EventArgs e)
        {
            if (cboPaymentRental.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกสัญญาการเช่าและงวดที่ต้องการแก้ไข", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rentalId = cboPaymentRental.SelectedValue.ToString();
            int installmentNo = (int)numInstallmentNo.Value;
            int month = cboInstallmentMonth.SelectedIndex + 1;
            DateTime payDate = dtpPaymentYear.Value.Date;
            decimal amount = numAmountPaid.Value;

            try
            {
                string sql = @"UPDATE RENTAL_PAYMENT 
                               SET InstallmentMonth = @InstallmentMonth, 
                                   PaymentYear = @PaymentYear, 
                                   AmountPaid = @AmountPaid 
                               WHERE RentalID = @RentalID AND InstallmentNo = @InstallmentNo";
                SqlParameter[] prms = {
                    new SqlParameter("@InstallmentMonth", month),
                    new SqlParameter("@PaymentYear", payDate),
                    new SqlParameter("@AmountPaid", amount),
                    new SqlParameter("@RentalID", rentalId),
                    new SqlParameter("@InstallmentNo", installmentNo)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(sql, prms);
                if (rows > 0)
                {
                    MessageBox.Show("แก้ไขการชำระเงินเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPayments();
                    LoadHistory();
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลการชำระเงินของสัญญาและงวดที่ระบุ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถแก้ไขได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPaymentDelete_Click(object sender, EventArgs e)
        {
            if (cboPaymentRental.SelectedValue == null)
            {
                MessageBox.Show("กรุณาเลือกสัญญาการเช่าและงวดที่ต้องการลบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rentalId = cboPaymentRental.SelectedValue.ToString();
            int installmentNo = (int)numInstallmentNo.Value;

            if (MessageBox.Show("คุณแน่ใจว่าต้องการลบข้อมูลงวดที่ " + installmentNo + " ของสัญญา " + rentalId + " หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM RENTAL_PAYMENT WHERE RentalID = @RentalID AND InstallmentNo = @InstallmentNo";
                    SqlParameter[] prms = {
                        new SqlParameter("@RentalID", rentalId),
                        new SqlParameter("@InstallmentNo", installmentNo)
                    };

                    DatabaseHelper.ExecuteNonQuery(sql, prms);
                    MessageBox.Show("ลบข้อมูลการชำระเงินเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnPaymentClear_Click(null, null);
                    LoadPayments();
                    LoadHistory();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถลบได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnPaymentClear_Click(object sender, EventArgs e)
        {
            if (cboPaymentRental.Items.Count > 0) cboPaymentRental.SelectedIndex = 0;
            numInstallmentNo.Value = 1;
            cboInstallmentMonth.SelectedIndex = 0;
            dtpPaymentYear.Value = DateTime.Today;
            numAmountPaid.Value = 0;
        }

        private void DgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPayments.Rows[e.RowIndex];
                string rentalId = row.Cells["รหัสการเช่า"].Value.ToString();
                cboPaymentRental.SelectedValue = rentalId;

                numInstallmentNo.Value = Convert.ToDecimal(row.Cells["งวดที่"].Value);
                int month = Convert.ToInt32(row.Cells["งวดเดือน"].Value);
                if (month >= 1 && month <= 12)
                {
                    cboInstallmentMonth.SelectedIndex = month - 1;
                }

                if (row.Cells["วันที่ชำระ"].Value != null && row.Cells["วันที่ชำระ"].Value != DBNull.Value)
                {
                    dtpPaymentYear.Value = Convert.ToDateTime(row.Cells["วันที่ชำระ"].Value);
                }

                numAmountPaid.Value = Convert.ToDecimal(row.Cells["จำนวนเงิน (บาท)"].Value);
            }
        }

        #endregion

        #region ==================== 7. ค้นหาการเช่าและการชำระค่าเช่าตามชื่อผู้เช่า (ข้อ 10) ====================

        private void LoadHistory(string tenantName = null)
        {
            try
            {
                string sql = @"SELECT R.RentalID AS [รหัสการเช่า], 
                                      R.RoomNo AS [หมายเลขห้อง], 
                                      U.FirstName + N' ' + U.LastName AS [ชื่อผู้เช่า], 
                                      U.Phone AS [เบอร์โทรศัพท์], 
                                      R.StartDate AS [วันที่เริ่มเช่า], 
                                      R.EndDate AS [วันที่เลิกเช่า],
                                      CASE 
                                        WHEN R.EndDate IS NULL OR R.EndDate >= CAST(GETDATE() AS DATE) 
                                        THEN N'กำลังเช่าอยู่' 
                                        ELSE N'สิ้นสุดสัญญา' 
                                      END AS [สถานะสัญญา]
                               FROM RENTAL R
                               INNER JOIN [USER] U ON R.UserID = U.UserID ";
                SqlParameter[] prms = null;

                if (!string.IsNullOrEmpty(tenantName))
                {
                    sql += "WHERE U.FirstName LIKE @Search OR U.LastName LIKE @Search ";
                    prms = new[] { new SqlParameter("@Search", "%" + tenantName.Trim() + "%") };
                }
                sql += "ORDER BY R.RentalID";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);
                dgvHistoryRentals.DataSource = dt;

                // Load payments for first row if available
                if (dgvHistoryRentals.Rows.Count > 0)
                {
                    dgvHistoryRentals.Rows[0].Selected = true;
                    string firstRentalId = dgvHistoryRentals.Rows[0].Cells["รหัสการเช่า"].Value.ToString();
                    LoadPaymentsForRental(firstRentalId);
                }
                else
                {
                    dgvHistoryPayments.DataSource = null;
                    lblHistoryTotalPaid.Text = "ยอดรวมเงินที่ชำระทั้งหมดในสัญญานี้: 0.00 บาท";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดประวัติการเช่า: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvHistoryRentals_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHistoryRentals.SelectedRows.Count > 0)
            {
                string rentalId = dgvHistoryRentals.SelectedRows[0].Cells["รหัสการเช่า"].Value.ToString();
                LoadPaymentsForRental(rentalId);
            }
        }

        private void LoadPaymentsForRental(string rentalId)
        {
            try
            {
                string sql = @"SELECT InstallmentNo AS [งวดที่], 
                                      InstallmentMonth AS [งวดเดือน], 
                                      PaymentYear AS [วันที่ชำระ], 
                                      AmountPaid AS [จำนวนเงินที่ชำระ (บาท)]
                               FROM RENTAL_PAYMENT
                               WHERE RentalID = @RentalID
                               ORDER BY InstallmentNo";
                SqlParameter[] prms = { new SqlParameter("@RentalID", rentalId) };

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, prms);
                dgvHistoryPayments.DataSource = dt;

                // Calculate total
                decimal total = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["จำนวนเงินที่ชำระ (บาท)"] != DBNull.Value)
                    {
                        total += Convert.ToDecimal(r["จำนวนเงินที่ชำระ (บาท)"]);
                    }
                }
                lblHistoryTotalPaid.Text = string.Format("ยอดรวมเงินที่ชำระทั้งหมดในสัญญา {0}: {1:N2} บาท", rentalId, total);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading payments for rental: " + ex.Message);
            }
        }

        private void BtnSearchHistory_Click(object sender, EventArgs e)
        {
            LoadHistory(txtSearchHistoryTenant.Text);
        }

        private void BtnResetHistory_Click(object sender, EventArgs e)
        {
            txtSearchHistoryTenant.Clear();
            LoadHistory();
        }

        #endregion

        #region ==================== Helper Methods ====================

        private void ShowImageSafe(PictureBox pic, string path)
        {
            try
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }

                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pic.Image = Image.FromStream(fs);
                    }
                }
            }
            catch
            {
                pic.Image = null;
            }
        }

        #endregion

        private void dgvHistoryRentals_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
