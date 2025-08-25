Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TBDesde_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TBDesde.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TBHasta_TextChanged(sender As Object, e As KeyPressEventArgs) Handles TBHasta.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub BGenerarFuncion_Click(sender As Object, e As EventArgs) Handles BGenerarFuncion.Click
        ' Validar si alguno de los campos está vacío
        If TBDesde.Text = "" Or TBHasta.Text = "" Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        ' Convertir a números enteros
        Dim desde As Integer = TBDesde.Text
        Dim hasta As Integer = TBHasta.Text

        ' Validar rango lógico
        If desde > hasta Then
            MsgBox("El valor 'Desde' debe ser menor o igual al valor 'Hasta'", MsgBoxStyle.Exclamation, "Rango inválido")
            Exit Sub
        End If

        ' Limpiar ListBox
        LBResultado.Items.Clear()

        ' Agregar números al ListBox
        For i As Integer = desde To hasta
            LBResultado.Items.Add(i)
        Next

        ' Graficar
        GraficarResultados()
    End Sub

    Private Sub LBResultado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LBResultado.SelectedIndexChanged
        'LBResultado.Text = ""
    End Sub

    Private Sub BPares_Click(sender As Object, e As EventArgs) Handles BPares.Click
        ' Validar si alguno de los campos está vacío
        If TBDesde.Text = "" Or TBHasta.Text = "" Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        ' Convertir a números enteros
        Dim desde As Integer = TBDesde.Text
        Dim hasta As Integer = TBHasta.Text

        ' Validar rango lógico
        If desde > hasta Then
            MsgBox("El valor 'Desde' debe ser menor o igual al valor 'Hasta'", MsgBoxStyle.Exclamation, "Rango inválido")
            Exit Sub
        End If

        ' Limpiar ListBox
        LBResultado.Items.Clear()

        ' Agregar números pares al ListBox
        For i As Integer = desde To hasta
            If i Mod 2 = 0 Then
                LBResultado.Items.Add(i)
            End If
        Next

        ' Graficar
        GraficarResultados()
    End Sub

    Private Sub BImpares_Click(sender As Object, e As EventArgs) Handles BImpares.Click
        ' Validar si alguno de los campos está vacío
        If TBDesde.Text = "" Or TBHasta.Text = "" Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        ' Convertir a números enteros
        Dim desde As Integer = TBDesde.Text
        Dim hasta As Integer = TBHasta.Text

        ' Validar rango lógico
        If desde > hasta Then
            MsgBox("El valor 'Desde' debe ser menor o igual al valor 'Hasta'", MsgBoxStyle.Exclamation, "Rango inválido")
            Exit Sub
        End If

        ' Limpiar ListBox
        LBResultado.Items.Clear()

        ' Agregar números impares al ListBox
        For i As Integer = desde To hasta
            If i Mod 2 <> 0 Then
                LBResultado.Items.Add(i)
            End If
        Next

        ' Graficar
        GraficarResultados()
    End Sub

    Private Function EsPrimo(n As Integer) As Boolean
        If n < 2 Then Return False
        If n = 2 Then Return True
        If n Mod 2 = 0 Then Return False

        Dim limite As Integer = CInt(Math.Sqrt(n))
        For i As Integer = 3 To limite Step 2
            If n Mod i = 0 Then
                Return False
            End If
        Next

        Return True
    End Function

    Private Sub BPrimos_Click(sender As Object, e As EventArgs) Handles BPrimos.Click
        ' Validar si alguno de los campos está vacío
        If TBDesde.Text = "" Or TBHasta.Text = "" Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        ' Convertir a números enteros
        Dim desde As Integer = TBDesde.Text
        Dim hasta As Integer = TBHasta.Text

        ' Validar rango lógico
        If desde > hasta Then
            MsgBox("El valor 'Desde' debe ser menor o igual al valor 'Hasta'", MsgBoxStyle.Exclamation, "Rango inválido")
            Exit Sub
        End If

        ' Limpiar ListBox
        LBResultado.Items.Clear()

        ' Agregar números primos al ListBox
        For i As Integer = desde To hasta
            If EsPrimo(i) Then
                LBResultado.Items.Add(i)
            End If
        Next

        ' Si no se encontraron primos, avisar
        If LBResultado.Items.Count = 0 Then
            MsgBox("No se encontraron números primos en el rango", MsgBoxStyle.Information, "Sin resultados")
        End If

        ' Graficar
        GraficarResultados()
    End Sub

    Private Sub GraficarResultados()
        ' Limpia puntos previos
        CResultado.Series("Series1").Points.Clear()

        ' Recorre cada ítem del ListBox
        For idx As Integer = 0 To LBResultado.Items.Count - 1
            Dim valor As Integer = CInt(LBResultado.Items(idx))
            CResultado.Series("Series1").Points.AddXY(idx + 1, valor)
        Next

        ' Ajustes opcionales de ejes
        CResultado.ChartAreas("ChartArea1").AxisX.Title = "Posición"
        CResultado.ChartAreas("ChartArea1").AxisY.Title = "Valor"
        CResultado.ChartAreas("ChartArea1").RecalculateAxesScale()
    End Sub
End Class
