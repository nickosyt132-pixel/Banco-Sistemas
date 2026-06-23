Imports System.Data.SqlClient

Module ModuloBanco

    ' ─── Conexión a SQL Server (Authentication) ──────────────────────────────
    Public Const ConnString As String =
    "Server=NICKOS13;Database=BancoSistemas;Integrated Security=True;TrustServerCertificate=True;"
    ' Reemplaza TU_SERVIDOR (ej. "localhost" o "localhost\SQLEXPRESS"),
    ' TU_USUARIO y TU_CONTRASEÑA con el login que creaste en SSMS.

    Private Function ObtenerConexion() As SqlConnection
        Return New SqlConnection(ConnString)
    End Function

    ' ─── Estructura de cuenta bancaria ───────────────────────────────────────
    Public Structure Cuenta
        Dim Numero As String
        Dim Titular As String
        Dim PIN As String
        Dim Saldo As Decimal
        Dim Activa As Boolean
        Dim Historial As List(Of String)
    End Structure

    ' ─── Caché en memoria, ahora alimentada desde SQL Server ────────────────
    Public Cuentas As New List(Of Cuenta)

    ' ─── Sesión activa ────────────────────────────────────────────────────────
    Public IndiceActivo As Integer = -1
    Public IntentosFallidos As Integer = 0

    ' ─── Colores del tema (sin cambios) ───────────────────────────────────────
    Public ReadOnly ColorFondo As Color = Color.FromArgb(10, 25, 47)
    Public ReadOnly ColorPanel As Color = Color.FromArgb(17, 34, 64)
    Public ReadOnly ColorTarjeta As Color = Color.FromArgb(22, 43, 77)
    Public ReadOnly ColorDorado As Color = Color.FromArgb(212, 175, 55)
    Public ReadOnly ColorDoradoClaro As Color = Color.FromArgb(255, 215, 80)
    Public ReadOnly ColorTexto As Color = Color.FromArgb(226, 232, 240)
    Public ReadOnly ColorSubtexto As Color = Color.FromArgb(148, 163, 184)
    Public ReadOnly ColorExito As Color = Color.FromArgb(52, 211, 153)
    Public ReadOnly ColorError As Color = Color.FromArgb(248, 113, 113)
    Public ReadOnly ColorBoton As Color = Color.FromArgb(212, 175, 55)
    Public ReadOnly ColorBotonHover As Color = Color.FromArgb(255, 215, 80)

    ' ─── Carga inicial desde SQL Server ──────────────────────────────────────
    Public Sub CargarCuentas()
        Cuentas.Clear()
        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("SELECT Numero, Titular, PIN, Saldo, Activa FROM Cuentas", cn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    Cuentas.Add(New Cuenta With {
                        .Numero = rd("Numero").ToString(),
                        .Titular = rd("Titular").ToString(),
                        .PIN = rd("PIN").ToString(),
                        .Saldo = Convert.ToDecimal(rd("Saldo")),
                        .Activa = Convert.ToBoolean(rd("Activa")),
                        .Historial = New List(Of String)
                    })
                End While
            End Using
        End Using

        For i = 0 To Cuentas.Count - 1
            CargarHistorial(i)
        Next
    End Sub

    Private Sub CargarHistorial(indice As Integer)
        Dim c = Cuentas(indice)
        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("SELECT Descripcion, Fecha FROM Movimientos WHERE NumeroCuenta = @Numero ORDER BY Fecha", cn)
            cmd.Parameters.AddWithValue("@Numero", c.Numero)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    Dim fecha = Convert.ToDateTime(rd("Fecha"))
                    c.Historial.Add($"[{fecha:dd/MM/yyyy HH:mm}]  {rd("Descripcion")}")
                End While
            End Using
        End Using
        Cuentas(indice) = c
    End Sub

    Private Sub ActualizarSaldoEnBD(numero As String, nuevoSaldo As Decimal)
        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("UPDATE Cuentas SET Saldo = @Saldo WHERE Numero = @Numero", cn)
            cmd.Parameters.AddWithValue("@Saldo", nuevoSaldo)
            cmd.Parameters.AddWithValue("@Numero", numero)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' ─── Registro de cuentas nuevas ──────────────────────────────────────────
    Public Function RegistrarCuenta(numero As String, titular As String, pin As String) As Boolean
        If BuscarCuenta(numero) <> -1 Then Return False

        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("INSERT INTO Cuentas (Numero, Titular, PIN, Saldo) VALUES (@Numero, @Titular, @PIN, 0)", cn)
            cmd.Parameters.AddWithValue("@Numero", numero)
            cmd.Parameters.AddWithValue("@Titular", titular)
            cmd.Parameters.AddWithValue("@PIN", pin)
            cmd.ExecuteNonQuery()
        End Using

        Cuentas.Add(New Cuenta With {
            .Numero = numero,
            .Titular = titular,
            .PIN = pin,
            .Saldo = 0D,
            .Historial = New List(Of String)
        })
        Return True
    End Function

    ' ─── Helpers existentes (misma lógica, ahora con escritura a BD) ─────────
    Public Function BuscarCuenta(numero As String) As Integer
        For i = 0 To Cuentas.Count - 1
            If Cuentas(i).Numero = numero Then Return i
        Next
        Return -1
    End Function

    Public Sub RegistrarMovimiento(indice As Integer, descripcion As String)
        Dim c As Cuenta = Cuentas(indice)
        Dim fecha = DateTime.Now
        c.Historial.Add($"[{fecha:dd/MM/yyyy HH:mm}]  {descripcion}")
        Cuentas(indice) = c

        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("INSERT INTO Movimientos (NumeroCuenta, Descripcion, Fecha) VALUES (@Numero, @Desc, @Fecha)", cn)
            cmd.Parameters.AddWithValue("@Numero", c.Numero)
            cmd.Parameters.AddWithValue("@Desc", descripcion)
            cmd.Parameters.AddWithValue("@Fecha", fecha)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub Depositar(indice As Integer, monto As Decimal)
        If Not Cuentas(indice).Activa Then Exit Sub
        Dim c As Cuenta = Cuentas(indice)
        c.Saldo += monto
        Cuentas(indice) = c
        ActualizarSaldoEnBD(c.Numero, c.Saldo)
        RegistrarMovimiento(indice, $"Depósito  +${monto:N2}")
    End Sub

    Public Function Retirar(indice As Integer, monto As Decimal) As Boolean
        If Not Cuentas(indice).Activa Then Return False
        Dim c As Cuenta = Cuentas(indice)
        If monto > c.Saldo Then Return False
        c.Saldo -= monto
        Cuentas(indice) = c
        ActualizarSaldoEnBD(c.Numero, c.Saldo)
        RegistrarMovimiento(indice, $"Retiro    -${monto:N2}")
        Return True
    End Function

    Public Function Transferir(origen As Integer, destino As Integer, monto As Decimal) As Boolean
        If Not Cuentas(origen).Activa Then Return False
        If monto > Cuentas(origen).Saldo Then Return False
        Dim co As Cuenta = Cuentas(origen)
        Dim cd As Cuenta = Cuentas(destino)
        co.Saldo -= monto
        cd.Saldo += monto
        Cuentas(origen) = co
        Cuentas(destino) = cd
        ActualizarSaldoEnBD(co.Numero, co.Saldo)
        ActualizarSaldoEnBD(cd.Numero, cd.Saldo)
        RegistrarMovimiento(origen, $"Transferencia a {Cuentas(destino).Numero}  -${monto:N2}")
        RegistrarMovimiento(destino, $"Transferencia de {Cuentas(origen).Numero}  +${monto:N2}")
        Return True
    End Function

    Public Sub ConfigurarForm(titulo As String, labelMonto As String,
                                   lblT As Label, lblM As Label, txt As TextBox,
                                   btn As Button, lblR As Label, colorBtn As Color)
        lblT.Text = titulo
        lblT.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblT.ForeColor = ColorDorado
        lblT.Size = New Size(360, 36)
        lblT.Location = New Point(30, 30)

        lblM.Text = labelMonto
        lblM.Font = New Font("Segoe UI", 9)
        lblM.ForeColor = ColorSubtexto
        lblM.Size = New Size(360, 20)
        lblM.Location = New Point(30, 100)

        txt.Font = New Font("Segoe UI", 16)
        txt.ForeColor = ColorTexto
        txt.BackColor = ColorTarjeta
        txt.BorderStyle = BorderStyle.FixedSingle
        txt.Size = New Size(360, 44)
        txt.Location = New Point(30, 126)

        btn.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btn.ForeColor = ColorFondo
        btn.BackColor = colorBtn
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Size = New Size(360, 48)
        btn.Location = New Point(30, 210)
        btn.Cursor = Cursors.Hand

        lblR.Font = New Font("Segoe UI", 9)
        lblR.Size = New Size(360, 40)
        lblR.Location = New Point(30, 278)
        lblR.TextAlign = ContentAlignment.MiddleCenter
    End Sub

    Public Sub CambiarEstadoTarjeta(indice As Integer, estado As Boolean)
        Dim c As Cuenta = Cuentas(indice)
        c.Activa = estado
        Cuentas(indice) = c

        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand("UPDATE Cuentas SET Activa = @Activa WHERE Numero = @Numero", cn)
            cmd.Parameters.AddWithValue("@Activa", estado)
            cmd.Parameters.AddWithValue("@Numero", c.Numero)
            cmd.ExecuteNonQuery()
        End Using

        Dim accion = If(estado, "Tarjeta activada", "Tarjeta desactivada")
        RegistrarMovimiento(indice, accion)
    End Sub

    Public Function GenerarCodigoRetiro(indice As Integer, monto As Decimal) As String
        If Not Cuentas(indice).Activa Then Return ""
        If monto > Cuentas(indice).Saldo Then Return ""

        ' Genera código de 6 dígitos aleatorio
        Dim rnd As New Random()
        Dim codigo = rnd.Next(100000, 999999).ToString()
        Dim expiracion = DateTime.Now.AddMinutes(10)

        Using cn = ObtenerConexion()
            cn.Open()
            ' Limpia códigos viejos de esta cuenta antes de generar uno nuevo
            Dim cmdLimpiar As New SqlCommand(
                "DELETE FROM CodigosRetiro WHERE NumeroCuenta = @Numero", cn)
            cmdLimpiar.Parameters.AddWithValue("@Numero", Cuentas(indice).Numero)
            cmdLimpiar.ExecuteNonQuery()

            Dim cmd As New SqlCommand(
                "INSERT INTO CodigosRetiro (Codigo, NumeroCuenta, Monto, Expiracion, Usado)
             VALUES (@Codigo, @Numero, @Monto, @Exp, 0)", cn)
            cmd.Parameters.AddWithValue("@Codigo", codigo)
            cmd.Parameters.AddWithValue("@Numero", Cuentas(indice).Numero)
            cmd.Parameters.AddWithValue("@Monto", monto)
            cmd.Parameters.AddWithValue("@Exp", expiracion)
            cmd.ExecuteNonQuery()
        End Using

        Return codigo
    End Function

    Public Function EjecutarRetiroConCodigo(indice As Integer, codigo As String) As String
        ' Devuelve "" si todo ok, o el mensaje de error

        If Not Cuentas(indice).Activa Then Return "La tarjeta está bloqueada."

        Using cn = ObtenerConexion()
            cn.Open()
            Dim cmd As New SqlCommand(
                "SELECT Monto, Expiracion, Usado FROM CodigosRetiro
             WHERE Codigo = @Codigo AND NumeroCuenta = @Numero", cn)
            cmd.Parameters.AddWithValue("@Codigo", codigo)
            cmd.Parameters.AddWithValue("@Numero", Cuentas(indice).Numero)

            Using rd = cmd.ExecuteReader()
                If Not rd.Read() Then Return "Código inválido o no pertenece a esta cuenta."

                If Convert.ToBoolean(rd("Usado")) Then Return "Este código ya fue utilizado."
                If Convert.ToDateTime(rd("Expiracion")) < DateTime.Now Then Return "El código ha expirado."

                Dim monto = Convert.ToDecimal(rd("Monto"))
                rd.Close()

                If monto > Cuentas(indice).Saldo Then Return "Saldo insuficiente."

                ' Marca como usado
                Dim cmdUsar As New SqlCommand(
                    "UPDATE CodigosRetiro SET Usado = 1 WHERE Codigo = @Codigo", cn)
                cmdUsar.Parameters.AddWithValue("@Codigo", codigo)
                cmdUsar.ExecuteNonQuery()

                ' Aplica el retiro
                Dim c As Cuenta = Cuentas(indice)
                c.Saldo -= monto
                Cuentas(indice) = c
                ActualizarSaldoEnBD(c.Numero, c.Saldo)
                RegistrarMovimiento(indice, $"Retiro sin tarjeta  -${monto:N2}")

                Return ""
            End Using
        End Using
    End Function

End Module