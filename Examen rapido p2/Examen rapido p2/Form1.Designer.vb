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
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.seg = New System.Windows.Forms.Label()
        Me.mil = New System.Windows.Forms.Label()
        Me.min = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.startcrono = New System.Windows.Forms.Button()
        Me.resetcrono = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.starttemp = New System.Windows.Forms.Button()
        Me.resttemp = New System.Windows.Forms.Button()
        Me.tiempo1 = New System.Windows.Forms.Button()
        Me.tiempo2 = New System.Windows.Forms.Button()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(90, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(137, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cronómetro"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'seg
        '
        Me.seg.AutoSize = True
        Me.seg.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.seg.Location = New System.Drawing.Point(124, 72)
        Me.seg.Name = "seg"
        Me.seg.Size = New System.Drawing.Size(64, 44)
        Me.seg.TabIndex = 2
        Me.seg.Text = "00"
        Me.seg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'mil
        '
        Me.mil.AutoSize = True
        Me.mil.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mil.Location = New System.Drawing.Point(203, 72)
        Me.mil.Name = "mil"
        Me.mil.Size = New System.Drawing.Size(64, 44)
        Me.mil.TabIndex = 3
        Me.mil.Text = "00"
        Me.mil.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'min
        '
        Me.min.AutoSize = True
        Me.min.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.min.Location = New System.Drawing.Point(45, 72)
        Me.min.Name = "min"
        Me.min.Size = New System.Drawing.Size(64, 44)
        Me.min.TabIndex = 1
        Me.min.Text = "00"
        Me.min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(98, 72)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(32, 44)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = ":"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(180, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(32, 44)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "."
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(60, 120)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(28, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "mins"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(139, 120)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(29, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "segs"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(218, 120)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "milseg"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1
        '
        'startcrono
        '
        Me.startcrono.Location = New System.Drawing.Point(55, 162)
        Me.startcrono.Name = "startcrono"
        Me.startcrono.Size = New System.Drawing.Size(75, 23)
        Me.startcrono.TabIndex = 9
        Me.startcrono.Text = "Start"
        Me.startcrono.UseVisualStyleBackColor = True
        '
        'resetcrono
        '
        Me.resetcrono.Location = New System.Drawing.Point(179, 162)
        Me.resetcrono.Name = "resetcrono"
        Me.resetcrono.Size = New System.Drawing.Size(75, 23)
        Me.resetcrono.TabIndex = 10
        Me.resetcrono.Text = "Reset"
        Me.resetcrono.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(79, 247)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(157, 26)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "Temporizador"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(45, 316)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(64, 44)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "00"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(100, 316)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(32, 44)
        Me.Label9.TabIndex = 13
        Me.Label9.Text = ":"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(124, 316)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(64, 44)
        Me.Label10.TabIndex = 14
        Me.Label10.Text = "00"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(60, 360)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(28, 13)
        Me.Label11.TabIndex = 15
        Me.Label11.Text = "mins"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(138, 360)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(29, 13)
        Me.Label12.TabIndex = 16
        Me.Label12.Text = "segs"
        '
        'starttemp
        '
        Me.starttemp.Location = New System.Drawing.Point(55, 402)
        Me.starttemp.Name = "starttemp"
        Me.starttemp.Size = New System.Drawing.Size(75, 23)
        Me.starttemp.TabIndex = 17
        Me.starttemp.Text = "Start"
        Me.starttemp.UseVisualStyleBackColor = True
        '
        'resttemp
        '
        Me.resttemp.Location = New System.Drawing.Point(179, 402)
        Me.resttemp.Name = "resttemp"
        Me.resttemp.Size = New System.Drawing.Size(75, 23)
        Me.resttemp.TabIndex = 18
        Me.resttemp.Text = "Reset"
        Me.resttemp.UseVisualStyleBackColor = True
        '
        'tiempo1
        '
        Me.tiempo1.Location = New System.Drawing.Point(194, 316)
        Me.tiempo1.Name = "tiempo1"
        Me.tiempo1.Size = New System.Drawing.Size(75, 23)
        Me.tiempo1.TabIndex = 19
        Me.tiempo1.Text = "5 min"
        Me.tiempo1.UseVisualStyleBackColor = True
        '
        'tiempo2
        '
        Me.tiempo2.Location = New System.Drawing.Point(194, 350)
        Me.tiempo2.Name = "tiempo2"
        Me.tiempo2.Size = New System.Drawing.Size(75, 23)
        Me.tiempo2.TabIndex = 20
        Me.tiempo2.Text = "1 min"
        Me.tiempo2.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(317, 520)
        Me.Controls.Add(Me.tiempo2)
        Me.Controls.Add(Me.tiempo1)
        Me.Controls.Add(Me.resttemp)
        Me.Controls.Add(Me.starttemp)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.resetcrono)
        Me.Controls.Add(Me.startcrono)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.mil)
        Me.Controls.Add(Me.seg)
        Me.Controls.Add(Me.min)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents seg As Label
    Friend WithEvents mil As Label
    Friend WithEvents min As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents startcrono As Button
    Friend WithEvents resetcrono As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents starttemp As Button
    Friend WithEvents resttemp As Button
    Friend WithEvents tiempo1 As Button
    Friend WithEvents tiempo2 As Button
    Friend WithEvents Timer2 As Timer
End Class
