<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.LDesde = New System.Windows.Forms.Label()
        Me.LHasta = New System.Windows.Forms.Label()
        Me.TBDesde = New System.Windows.Forms.TextBox()
        Me.TBHasta = New System.Windows.Forms.TextBox()
        Me.LListaDeNumeros = New System.Windows.Forms.Label()
        Me.BGenerarFuncion = New System.Windows.Forms.Button()
        Me.LBResultado = New System.Windows.Forms.ListBox()
        Me.BPares = New System.Windows.Forms.Button()
        Me.BImpares = New System.Windows.Forms.Button()
        Me.BPrimos = New System.Windows.Forms.Button()
        Me.CResultado = New System.Windows.Forms.DataVisualization.Charting.Chart()
        CType(Me.CResultado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LDesde
        '
        Me.LDesde.AutoSize = True
        Me.LDesde.Location = New System.Drawing.Point(14, 73)
        Me.LDesde.Name = "LDesde"
        Me.LDesde.Size = New System.Drawing.Size(48, 16)
        Me.LDesde.TabIndex = 0
        Me.LDesde.Text = "Desde"
        '
        'LHasta
        '
        Me.LHasta.AutoSize = True
        Me.LHasta.Location = New System.Drawing.Point(14, 128)
        Me.LHasta.Name = "LHasta"
        Me.LHasta.Size = New System.Drawing.Size(43, 16)
        Me.LHasta.TabIndex = 1
        Me.LHasta.Text = "Hasta"
        '
        'TBDesde
        '
        Me.TBDesde.Location = New System.Drawing.Point(109, 73)
        Me.TBDesde.Name = "TBDesde"
        Me.TBDesde.Size = New System.Drawing.Size(100, 22)
        Me.TBDesde.TabIndex = 2
        '
        'TBHasta
        '
        Me.TBHasta.Location = New System.Drawing.Point(109, 128)
        Me.TBHasta.Name = "TBHasta"
        Me.TBHasta.Size = New System.Drawing.Size(100, 22)
        Me.TBHasta.TabIndex = 3
        '
        'LListaDeNumeros
        '
        Me.LListaDeNumeros.AutoSize = True
        Me.LListaDeNumeros.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.LListaDeNumeros.Location = New System.Drawing.Point(250, 9)
        Me.LListaDeNumeros.Name = "LListaDeNumeros"
        Me.LListaDeNumeros.Size = New System.Drawing.Size(247, 36)
        Me.LListaDeNumeros.TabIndex = 5
        Me.LListaDeNumeros.Text = "Lista de Numeros"
        '
        'BGenerarFuncion
        '
        Me.BGenerarFuncion.Location = New System.Drawing.Point(35, 169)
        Me.BGenerarFuncion.Name = "BGenerarFuncion"
        Me.BGenerarFuncion.Size = New System.Drawing.Size(146, 23)
        Me.BGenerarFuncion.TabIndex = 6
        Me.BGenerarFuncion.Text = "Generar Funcion"
        Me.BGenerarFuncion.UseVisualStyleBackColor = True
        '
        'LBResultado
        '
        Me.LBResultado.FormattingEnabled = True
        Me.LBResultado.ItemHeight = 16
        Me.LBResultado.Location = New System.Drawing.Point(215, 73)
        Me.LBResultado.Name = "LBResultado"
        Me.LBResultado.Size = New System.Drawing.Size(93, 244)
        Me.LBResultado.TabIndex = 7
        '
        'BPares
        '
        Me.BPares.Location = New System.Drawing.Point(35, 212)
        Me.BPares.Name = "BPares"
        Me.BPares.Size = New System.Drawing.Size(146, 23)
        Me.BPares.TabIndex = 8
        Me.BPares.Text = "Numeros Pares"
        Me.BPares.UseVisualStyleBackColor = True
        '
        'BImpares
        '
        Me.BImpares.Location = New System.Drawing.Point(35, 253)
        Me.BImpares.Name = "BImpares"
        Me.BImpares.Size = New System.Drawing.Size(146, 23)
        Me.BImpares.TabIndex = 9
        Me.BImpares.Text = "Numeros Impares"
        Me.BImpares.UseVisualStyleBackColor = True
        '
        'BPrimos
        '
        Me.BPrimos.Location = New System.Drawing.Point(35, 292)
        Me.BPrimos.Name = "BPrimos"
        Me.BPrimos.Size = New System.Drawing.Size(146, 23)
        Me.BPrimos.TabIndex = 10
        Me.BPrimos.Text = "Numeros Primos"
        Me.BPrimos.UseVisualStyleBackColor = True
        '
        'CResultado
        '
        ChartArea1.Name = "ChartArea1"
        Me.CResultado.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.CResultado.Legends.Add(Legend1)
        Me.CResultado.Location = New System.Drawing.Point(314, 73)
        Me.CResultado.Name = "CResultado"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.CResultado.Series.Add(Series1)
        Me.CResultado.Size = New System.Drawing.Size(474, 244)
        Me.CResultado.TabIndex = 11
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.CResultado)
        Me.Controls.Add(Me.BPrimos)
        Me.Controls.Add(Me.BImpares)
        Me.Controls.Add(Me.BPares)
        Me.Controls.Add(Me.LBResultado)
        Me.Controls.Add(Me.BGenerarFuncion)
        Me.Controls.Add(Me.LListaDeNumeros)
        Me.Controls.Add(Me.TBHasta)
        Me.Controls.Add(Me.TBDesde)
        Me.Controls.Add(Me.LHasta)
        Me.Controls.Add(Me.LDesde)
        Me.Name = "Form1"
        Me.Text = "Formulario4"
        CType(Me.CResultado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LDesde As Label
    Friend WithEvents LHasta As Label
    Friend WithEvents TBDesde As TextBox
    Friend WithEvents TBHasta As TextBox
    Friend WithEvents LListaDeNumeros As Label
    Friend WithEvents BGenerarFuncion As Button
    Friend WithEvents LBResultado As ListBox
    Friend WithEvents BPares As Button
    Friend WithEvents BImpares As Button
    Friend WithEvents BPrimos As Button
    Friend WithEvents CResultado As DataVisualization.Charting.Chart
End Class
