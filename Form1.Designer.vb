<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtA = New System.Windows.Forms.TextBox()
        Me.txtB = New System.Windows.Forms.TextBox()
        Me.lblResultat = New System.Windows.Forms.Label()
        Me.BtnEqual = New System.Windows.Forms.Button()
        Me.Btn_plus = New System.Windows.Forms.Button()
        Me.Btn_Minus = New System.Windows.Forms.Button()
        Me.Btn_Multiply = New System.Windows.Forms.Button()
        Me.Btn_Division = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtA
        '
        Me.txtA.Location = New System.Drawing.Point(162, 12)
        Me.txtA.Name = "txtA"
        Me.txtA.Size = New System.Drawing.Size(173, 20)
        Me.txtA.TabIndex = 1
        Me.txtA.Text = "a"
        '
        'txtB
        '
        Me.txtB.Location = New System.Drawing.Point(362, 12)
        Me.txtB.Name = "txtB"
        Me.txtB.Size = New System.Drawing.Size(165, 20)
        Me.txtB.TabIndex = 2
        Me.txtB.Text = "b"
        '
        'lblResultat
        '
        Me.lblResultat.AutoSize = True
        Me.lblResultat.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblResultat.Location = New System.Drawing.Point(301, 136)
        Me.lblResultat.Name = "lblResultat"
        Me.lblResultat.Size = New System.Drawing.Size(76, 24)
        Me.lblResultat.TabIndex = 3
        Me.lblResultat.Text = "Resultat"
        '
        'BtnEqual
        '
        Me.BtnEqual.Location = New System.Drawing.Point(162, 175)
        Me.BtnEqual.Name = "BtnEqual"
        Me.BtnEqual.Size = New System.Drawing.Size(365, 67)
        Me.BtnEqual.TabIndex = 4
        Me.BtnEqual.Text = "Reset"
        Me.BtnEqual.UseVisualStyleBackColor = True
        '
        'Btn_plus
        '
        Me.Btn_plus.Location = New System.Drawing.Point(162, 44)
        Me.Btn_plus.Name = "Btn_plus"
        Me.Btn_plus.Size = New System.Drawing.Size(75, 67)
        Me.Btn_plus.TabIndex = 5
        Me.Btn_plus.Text = "  +   "
        Me.Btn_plus.UseVisualStyleBackColor = True
        '
        'Btn_Minus
        '
        Me.Btn_Minus.Location = New System.Drawing.Point(260, 44)
        Me.Btn_Minus.Name = "Btn_Minus"
        Me.Btn_Minus.Size = New System.Drawing.Size(75, 67)
        Me.Btn_Minus.TabIndex = 6
        Me.Btn_Minus.Text = "   -    "
        Me.Btn_Minus.UseVisualStyleBackColor = True
        '
        'Btn_Multiply
        '
        Me.Btn_Multiply.Location = New System.Drawing.Point(452, 44)
        Me.Btn_Multiply.Name = "Btn_Multiply"
        Me.Btn_Multiply.Size = New System.Drawing.Size(75, 67)
        Me.Btn_Multiply.TabIndex = 7
        Me.Btn_Multiply.Text = "*"
        Me.Btn_Multiply.UseVisualStyleBackColor = True
        '
        'Btn_Division
        '
        Me.Btn_Division.Location = New System.Drawing.Point(362, 44)
        Me.Btn_Division.Name = "Btn_Division"
        Me.Btn_Division.Size = New System.Drawing.Size(75, 67)
        Me.Btn_Division.TabIndex = 8
        Me.Btn_Division.Text = "/"
        Me.Btn_Division.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Btn_Division)
        Me.Controls.Add(Me.Btn_Multiply)
        Me.Controls.Add(Me.Btn_Minus)
        Me.Controls.Add(Me.Btn_plus)
        Me.Controls.Add(Me.BtnEqual)
        Me.Controls.Add(Me.lblResultat)
        Me.Controls.Add(Me.txtB)
        Me.Controls.Add(Me.txtA)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtA As TextBox
    Friend WithEvents txtB As TextBox
    Friend WithEvents lblResultat As Label
    Friend WithEvents BtnEqual As Button
    Friend WithEvents Btn_plus As Button
    Friend WithEvents Btn_Minus As Button
    Friend WithEvents Btn_Multiply As Button
    Friend WithEvents Btn_Division As Button
End Class
