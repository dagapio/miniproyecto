<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.mainPanel = New System.Windows.Forms.Panel()
        Me.mainTableLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.titleLabel = New System.Windows.Forms.Label()
        Me.subtitleLabel = New System.Windows.Forms.Label()
        Me.namePanel = New System.Windows.Forms.Panel()
        Me.nameLabel = New System.Windows.Forms.Label()
        Me.nameTextBox = New System.Windows.Forms.TextBox()
        Me.emailPanel = New System.Windows.Forms.Panel()
        Me.emailLabel = New System.Windows.Forms.Label()
        Me.emailComboBox = New System.Windows.Forms.ComboBox()
        Me.passwordPanel = New System.Windows.Forms.Panel()
        Me.passwordLabel = New System.Windows.Forms.Label()
        Me.passwordTextBox = New System.Windows.Forms.TextBox()
        Me.signUpButton = New System.Windows.Forms.Button()
        Me.mainPanel.SuspendLayout()
        Me.mainTableLayout.SuspendLayout()
        Me.namePanel.SuspendLayout()
        Me.emailPanel.SuspendLayout()
        Me.passwordPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'mainPanel
        '
        Me.mainPanel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.mainPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.mainPanel.Controls.Add(Me.mainTableLayout)
        Me.mainPanel.Location = New System.Drawing.Point(200, 50)
        Me.mainPanel.Name = "mainPanel"
        Me.mainPanel.Size = New System.Drawing.Size(400, 500)
        Me.mainPanel.TabIndex = 0
        '
        'mainTableLayout
        '
        Me.mainTableLayout.BackColor = System.Drawing.Color.Transparent
        Me.mainTableLayout.ColumnCount = 1
        Me.mainTableLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mainTableLayout.Controls.Add(Me.titleLabel, 0, 0)
        Me.mainTableLayout.Controls.Add(Me.subtitleLabel, 0, 1)
        Me.mainTableLayout.Controls.Add(Me.namePanel, 0, 2)
        Me.mainTableLayout.Controls.Add(Me.emailPanel, 0, 3)
        Me.mainTableLayout.Controls.Add(Me.passwordPanel, 0, 4)
        Me.mainTableLayout.Controls.Add(Me.signUpButton, 0, 5)
        Me.mainTableLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainTableLayout.Location = New System.Drawing.Point(0, 0)
        Me.mainTableLayout.Name = "mainTableLayout"
        Me.mainTableLayout.Padding = New System.Windows.Forms.Padding(20)
        Me.mainTableLayout.RowCount = 6
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mainTableLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.mainTableLayout.Size = New System.Drawing.Size(400, 500)
        Me.mainTableLayout.TabIndex = 0
        '
        'titleLabel
        '
        Me.titleLabel.AutoSize = True
        Me.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.titleLabel.ForeColor = System.Drawing.Color.White
        Me.titleLabel.Location = New System.Drawing.Point(20, 20)
        Me.titleLabel.Margin = New System.Windows.Forms.Padding(0)
        Me.titleLabel.Name = "titleLabel"
        Me.titleLabel.Size = New System.Drawing.Size(360, 70)
        Me.titleLabel.TabIndex = 0
        Me.titleLabel.Text = "Sign Up"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'subtitleLabel
        '
        Me.subtitleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.subtitleLabel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.subtitleLabel.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.subtitleLabel.Location = New System.Drawing.Point(20, 90)
        Me.subtitleLabel.Margin = New System.Windows.Forms.Padding(0)
        Me.subtitleLabel.Name = "subtitleLabel"
        Me.subtitleLabel.Size = New System.Drawing.Size(360, 60)
        Me.subtitleLabel.TabIndex = 1
        Me.subtitleLabel.Text = "Join us for movie tickets and exclusive offers."
        Me.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'namePanel
        '
        Me.namePanel.Controls.Add(Me.nameTextBox)
        Me.namePanel.Controls.Add(Me.nameLabel)
        Me.namePanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.namePanel.Location = New System.Drawing.Point(23, 153)
        Me.namePanel.Name = "namePanel"
        Me.namePanel.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.namePanel.Size = New System.Drawing.Size(354, 101)
        Me.namePanel.TabIndex = 2
        '
        'nameLabel
        '
        Me.nameLabel.AutoSize = True
        Me.nameLabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.nameLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nameLabel.ForeColor = System.Drawing.Color.White
        Me.nameLabel.Location = New System.Drawing.Point(0, 10)
        Me.nameLabel.Name = "nameLabel"
        Me.nameLabel.Size = New System.Drawing.Size(42, 15)
        Me.nameLabel.TabIndex = 0
        Me.nameLabel.Text = "Name"
        '
        'nameTextBox
        '
        Me.nameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.nameTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nameTextBox.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nameTextBox.ForeColor = System.Drawing.Color.White
        Me.nameTextBox.Location = New System.Drawing.Point(27, 35)
        Me.nameTextBox.MaxLength = 100
        Me.nameTextBox.Name = "nameTextBox"
        Me.nameTextBox.Size = New System.Drawing.Size(300, 25)
        Me.nameTextBox.TabIndex = 1
        '
        'emailPanel
        '
        Me.emailPanel.Controls.Add(Me.emailComboBox)
        Me.emailPanel.Controls.Add(Me.emailLabel)
        Me.emailPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.emailPanel.Location = New System.Drawing.Point(23, 260)
        Me.emailPanel.Name = "emailPanel"
        Me.emailPanel.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.emailPanel.Size = New System.Drawing.Size(354, 101)
        Me.emailPanel.TabIndex = 3
        '
        'emailLabel
        '
        Me.emailLabel.AutoSize = True
        Me.emailLabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.emailLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.emailLabel.ForeColor = System.Drawing.Color.White
        Me.emailLabel.Location = New System.Drawing.Point(0, 10)
        Me.emailLabel.Name = "emailLabel"
        Me.emailLabel.Size = New System.Drawing.Size(36, 15)
        Me.emailLabel.TabIndex = 0
        Me.emailLabel.Text = "Email"
        '
        'emailComboBox
        '
        Me.emailComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.emailComboBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.emailComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.emailComboBox.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.emailComboBox.ForeColor = System.Drawing.Color.White
        Me.emailComboBox.FormattingEnabled = True
        Me.emailComboBox.Location = New System.Drawing.Point(27, 35)
        Me.emailComboBox.Name = "emailComboBox"
        Me.emailComboBox.Size = New System.Drawing.Size(300, 25)
        Me.emailComboBox.TabIndex = 1
        '
        'passwordPanel
        '
        Me.passwordPanel.Controls.Add(Me.passwordTextBox)
        Me.passwordPanel.Controls.Add(Me.passwordLabel)
        Me.passwordPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.passwordPanel.Location = New System.Drawing.Point(23, 367)
        Me.passwordPanel.Name = "passwordPanel"
        Me.passwordPanel.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.passwordPanel.Size = New System.Drawing.Size(354, 101)
        Me.passwordPanel.TabIndex = 4
        '
        'passwordLabel
        '
        Me.passwordLabel.AutoSize = True
        Me.passwordLabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.passwordLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.passwordLabel.ForeColor = System.Drawing.Color.White
        Me.passwordLabel.Location = New System.Drawing.Point(0, 10)
        Me.passwordLabel.Name = "passwordLabel"
        Me.passwordLabel.Size = New System.Drawing.Size(57, 15)
        Me.passwordLabel.TabIndex = 0
        Me.passwordLabel.Text = "Password"
        '
        'passwordTextBox
        '
        Me.passwordTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.passwordTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.passwordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.passwordTextBox.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.passwordTextBox.ForeColor = System.Drawing.Color.White
        Me.passwordTextBox.Location = New System.Drawing.Point(27, 35)
        Me.passwordTextBox.MaxLength = 100
        Me.passwordTextBox.Name = "passwordTextBox"
        Me.passwordTextBox.Size = New System.Drawing.Size(300, 25)
        Me.passwordTextBox.TabIndex = 1
        Me.passwordTextBox.UseSystemPasswordChar = True
        '
        'signUpButton
        '
        Me.signUpButton.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.signUpButton.BackColor = System.Drawing.Color.White
        Me.signUpButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.signUpButton.FlatAppearance.BorderSize = 0
        Me.signUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.signUpButton.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.signUpButton.ForeColor = System.Drawing.Color.Black
        Me.signUpButton.Location = New System.Drawing.Point(50, 474)
        Me.signUpButton.Margin = New System.Windows.Forms.Padding(0, 20, 0, 0)
        Me.signUpButton.Name = "signUpButton"
        Me.signUpButton.Size = New System.Drawing.Size(300, 40)
        Me.signUpButton.TabIndex = 5
        Me.signUpButton.Text = "Sign Up"
        Me.signUpButton.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(800, 600)
        Me.Controls.Add(Me.mainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sign Up"
        Me.mainPanel.ResumeLayout(False)
        Me.mainTableLayout.ResumeLayout(False)
        Me.mainTableLayout.PerformLayout()
        Me.namePanel.ResumeLayout(False)
        Me.namePanel.PerformLayout()
        Me.emailPanel.ResumeLayout(False)
        Me.emailPanel.PerformLayout()
        Me.passwordPanel.ResumeLayout(False)
        Me.passwordPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mainPanel As System.Windows.Forms.Panel
    Friend WithEvents mainTableLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents titleLabel As System.Windows.Forms.Label
    Friend WithEvents subtitleLabel As System.Windows.Forms.Label
    Friend WithEvents namePanel As System.Windows.Forms.Panel
    Friend WithEvents nameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents nameLabel As System.Windows.Forms.Label
    Friend WithEvents emailPanel As System.Windows.Forms.Panel
    Friend WithEvents emailComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents emailLabel As System.Windows.Forms.Label
    Friend WithEvents passwordPanel As System.Windows.Forms.Panel
    Friend WithEvents passwordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents passwordLabel As System.Windows.Forms.Label
    Friend WithEvents signUpButton As System.Windows.Forms.Button
End Class
