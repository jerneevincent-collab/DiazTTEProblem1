Imports MySql.Data.MySqlClient

Public Class Form1

    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As DataTable

    Dim selectedId As Integer = 0

    Dim connectionString As String = "server=localhost;user id=root;password=123456;database=museum_db;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboCondition.Items.AddRange({"Excellent", "Good", "Fair", "Poor"})
        LoadData()
    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            conn = New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String =
                "INSERT INTO artifacts (artifact_name, country, year_found, `condition`)
                 VALUES (@artifact_name, @country, @year_found, @condition)"

            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@artifact_name", txtName.Text)
            cmd.Parameters.AddWithValue("@country", txtCountry.Text)
            cmd.Parameters.AddWithValue("@year_found", CInt(numYear.Value))
            cmd.Parameters.AddWithValue("@condition", cboCondition.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Record Saved!")

            conn.Close()
            LoadData()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub



    Private Sub LoadData()
        Try
            conn = New MySqlConnection(connectionString)
            conn.Open()

            da = New MySqlDataAdapter("SELECT id, artifact_name, country, year_found, `condition` FROM artifacts", conn)
            dt = New DataTable
            da.Fill(dt)

            dgvArtifacts.DataSource = dt

            conn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub



    Private Sub dgvArtifacts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvArtifacts.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvArtifacts.Rows(e.RowIndex)

            selectedId = CInt(row.Cells("id").Value)
            txtName.Text = row.Cells("artifact_name").Value.ToString()
            txtCountry.Text = row.Cells("country").Value.ToString()
            numYear.Value = CInt(row.Cells("year_found").Value)
            cboCondition.Text = row.Cells("condition").Value.ToString()
        End If
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If selectedId = 0 Then
            MessageBox.Show("Select a record first!")
            Exit Sub
        End If

        Try
            conn = New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String =
                "UPDATE artifacts SET
                    artifact_name=@artifact_name,
                    country=@country,
                    year_found=@year_found,
                    `condition`=@condition
                 WHERE id=@id"

            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@artifact_name", txtName.Text)
            cmd.Parameters.AddWithValue("@country", txtCountry.Text)
            cmd.Parameters.AddWithValue("@year_found", CInt(numYear.Value))
            cmd.Parameters.AddWithValue("@condition", cboCondition.Text)
            cmd.Parameters.AddWithValue("@id", selectedId)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Record Updated!")

            conn.Close()
            LoadData()
            ClearFields()
            selectedId = 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If selectedId = 0 Then
            MessageBox.Show("Select a record first!")
            Exit Sub
        End If

        Try
            conn = New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String = "DELETE FROM artifacts WHERE id=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", selectedId)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Record Deleted!")

            conn.Close()
            LoadData()
            ClearFields()
            selectedId = 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub



    Private Sub ClearFields()
        txtName.Clear()
        txtCountry.Clear()
        numYear.Value = numYear.Minimum
        cboCondition.SelectedIndex = -1
    End Sub

End Class
