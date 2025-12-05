using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace zent.Models
{
    public class FinanceDB
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-MAEEHQB\SQLEXPRESS;database=zenti;integrated security=true");

        // --- 1. Add Transaction ---
        public string AddTransaction(FinanceCls objcls)
        {
            try
            {
                // Use using statement for SqlCommand
                using (SqlCommand cmd = new SqlCommand("dbo.sp_AddTransaction", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@User_Id", objcls.User_Id);
                    cmd.Parameters.AddWithValue("@AccId", objcls.AccId);
                    cmd.Parameters.AddWithValue("@CId", objcls.CId);
                    cmd.Parameters.AddWithValue("@Amount", objcls.Amount);
                    cmd.Parameters.AddWithValue("@Descri", objcls.Descri ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TDate", objcls.TDate);
                    cmd.Parameters.AddWithValue("@TType", objcls.TType ?? (object)DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                return ("Transaction added successfully.");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return $"Error adding transaction: {ex.Message}";
            }
        }

        // --- 2. Get Account Balances ---
        public List<FinanceCls> GetAccountBalances(int userId)
        {
            var list = new List<FinanceCls>();

            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_GetUserAccountBalances", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@User_Id", userId);
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            var obj = new FinanceCls
                            {
                                AccId = Convert.ToInt32(sdr["AccId"]),
                                AccType = sdr["AccType"] as string ?? string.Empty,
                                CurBalance = sdr["CurBalance"] == DBNull.Value ? 0M : Convert.ToDecimal(sdr["CurBalance"])
                            };
                            list.Add(obj);
                        }
                    }
                }

                return list;
            }
            catch (Exception)
            {
                throw; 
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        // --- 3. Get Transaction History ---
        public List<FinanceCls> GetTransactionHistory(int userId)
        {
            var list = new List<FinanceCls>();

            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_GetTransactionHistory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@User_Id", userId);

                    con.Open();

                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            var obj = new FinanceCls
                            {
                                TId = Convert.ToInt32(sdr["TId"]),
                                Amount = sdr["Amount"] == DBNull.Value ? 0M : Convert.ToDecimal(sdr["Amount"]),
                                TDate = Convert.ToDateTime(sdr["TDate"]), 
                                TType = sdr["TType"] as string ?? string.Empty,
                                AccType = sdr["AccType"] as string ?? string.Empty,
                                CName = sdr["CName"] as string ?? string.Empty,
                                Descri = sdr["Descri"] as string ?? string.Empty
                            };
                            list.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching transaction history from database.", ex);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return list;
        }

        // --- 4. User Registration ---
        public string UserRegDB(FinanceCls objcls)
        {
            try
            {
                int regid = 1;
                using (SqlCommand maxid = new SqlCommand("sp_maxlogid", con))
                {
                    maxid.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    object result = maxid.ExecuteScalar();
                    con.Close();

                    if (result != null && result != DBNull.Value)
                    {
                        regid = Convert.ToInt32(result) + 1;
                    }
                    objcls.regId = regid;
                }
                using (SqlCommand cmd = new SqlCommand("sp_UserReg", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@na", objcls.UName);
                    cmd.Parameters.AddWithValue("@age", objcls.age);
                    cmd.Parameters.AddWithValue("@em", objcls.email);
                    cmd.Parameters.AddWithValue("@ph", objcls.phone);
                    cmd.Parameters.AddWithValue("@ge", objcls.gender);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                using (SqlCommand cmd2 = new SqlCommand("sp_loginins", con))
                {
                    cmd2.CommandType = CommandType.StoredProcedure;
                    cmd2.Parameters.AddWithValue("@rid", objcls.regId);
                    cmd2.Parameters.AddWithValue("@una", objcls.username);
                    cmd2.Parameters.AddWithValue("@pw", objcls.Passw);
                    cmd2.Parameters.AddWithValue("@ltype", objcls.ltype);
                    con.Open();
                    cmd2.ExecuteNonQuery();
                    con.Close();
                }
                return ("Registered succesfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }

        // --- 5. User Login ---
        public (string? userType, int regid) LoginDB(FinanceCls objcls)
        {
            string? userType = null;
            int regid = 0;

            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_VerifyLogin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", objcls.username);
                    cmd.Parameters.AddWithValue("@Password", objcls.Passw);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            userType = dr["LogType"] as string;
                            regid = dr["RegId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["RegId"]);
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw new Exception("Database Error:" + ex.Message);
            }
            return (userType, regid);
        }

        // --- 6. Update Account ---
        public string UpdateAccDB(FinanceCls objcls)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateAccount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AccId", objcls.AccId);
                    cmd.Parameters.AddWithValue("@AccType", objcls.AccType);
                    cmd.Parameters.AddWithValue("@NewBalance", objcls.CurBalance);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                return ("Updated Succesfully");
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }

        // --- 7. Add Account ---
        public string AddAccountDB(FinanceCls objcls)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("sp_AddAccount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@User_Id", objcls.User_Id);
                    cmd.Parameters.AddWithValue("@AccType", objcls.AccType);
                    cmd.Parameters.AddWithValue("@InitialBalance", objcls.CurBalance);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "Account created successfully.";
                }
            }
            catch (Exception ex)
            {
                return $"Error creating account: {ex.Message}";
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        // --- 8. Get Accounts for Dropdown ---
        public List<FinanceCls> GetAccounts(int userId)
        {
            var list = new List<FinanceCls>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_GetAccountsByUserId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@User_Id", userId);

                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            list.Add(new FinanceCls
                            {
                                AccId = Convert.ToInt32(sdr["AccId"]),
                                AccType = sdr["AccType"] as string ?? string.Empty
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching accounts: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return list;
        }

        // --- 9. Get Categories for Dropdown ---
        public List<FinanceCls> GetCategories()
        {
            var list = new List<FinanceCls>();
            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_GetAllCategories", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            list.Add(new FinanceCls
                            {
                                CId = Convert.ToInt32(sdr["CId"]),
                                CName = sdr["CName"] as string ?? string.Empty
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching categories: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return list;
        }

        // --- 10. Delete Transaction ---
        public string DeleteTransactionDB(int tId)
        {
            string result = "Transaction deletion failed.";

            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_DeleteTransaction", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TId", tId);
                    System.Data.SqlClient.SqlParameter outputParam = new System.Data.SqlClient.SqlParameter("@Result", System.Data.SqlDbType.NVarChar, 100);
                    outputParam.Direction = System.Data.ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    result = outputParam.Value?.ToString() ?? "Deletion executed, but no message returned.";
                }
            }
            catch (Exception ex)
            {
                result = "Database error: " + ex.Message;
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return result;
        }
        //11.Get Single Transaction
        public FinanceCls GetSingleTransaction(int tId)
        {
            FinanceCls? transaction = null;

            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT TId, AccId, CId, Amount, TDate, TType, Descri FROM TransTab WHERE TId = @TId", con))
                {
                    cmd.Parameters.AddWithValue("@TId", tId);
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.Read())
                        {
                            transaction = new FinanceCls
                            {
                                TId = Convert.ToInt32(sdr["TId"]),
                                AccId = Convert.ToInt32(sdr["AccId"]),
                                CId = Convert.ToInt32(sdr["CId"]),
                                Amount = sdr["Amount"] == DBNull.Value ? 0M : Convert.ToDecimal(sdr["Amount"]),
                                TDate = Convert.ToDateTime(sdr["TDate"]),
                                TType = sdr["TType"] as string ?? string.Empty,
                                Descri = sdr["Descri"] as string ?? string.Empty
                            };
                        }
                    }
                }
            }
            catch (Exception)
            {
                
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return transaction!; 
        }
        // Update Transaction

        public string UpdateTransactionDB(FinanceCls objcls)
        {
            string result = "Transaction update failed.";
            try
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_UpdateTransaction", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TId", objcls.TId);
                    cmd.Parameters.AddWithValue("@NewAccId", objcls.AccId);
                    cmd.Parameters.AddWithValue("@NewCId", objcls.CId);
                    cmd.Parameters.AddWithValue("@NewAmount", objcls.Amount);
                    cmd.Parameters.AddWithValue("@NewTDate", objcls.TDate);
                    cmd.Parameters.AddWithValue("@NewTType", objcls.TType);
                    cmd.Parameters.AddWithValue("@NewDescri", objcls.Descri ?? (object)DBNull.Value);
                    SqlParameter outputParam = new SqlParameter("@Result", SqlDbType.NVarChar, 100);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = outputParam.Value?.ToString() ?? "Update executed, but no message returned.";
                }
            }
            catch (Exception ex)
            {
                result = "Database error during update: " + ex.Message;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return result;
        }

    }
}