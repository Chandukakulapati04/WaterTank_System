<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WATER_TANK
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WATER_TANK))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.WaterPump1 = New AdvancedHMIControls.WaterPump()
        Me.OpcDaCom1 = New AdvancedHMIDrivers.OpcDaCom(Me.components)
        Me.PilotLight1 = New AdvancedHMIControls.PilotLight()
        Me.PilotLight2 = New AdvancedHMIControls.PilotLight()
        Me.PilotLight3 = New AdvancedHMIControls.PilotLight()
        Me.PilotLight4 = New AdvancedHMIControls.PilotLight()
        Me.Tank1 = New AdvancedHMIControls.Tank()
        Me.Pipe1 = New AdvancedHMIControls.Pipe()
        Me.BarMeter1 = New AdvancedHMIControls.BarMeter()
        Me.Pipe3 = New AdvancedHMIControls.Pipe()
        Me.Pipe4 = New AdvancedHMIControls.Pipe()
        Me.Pipe2 = New AdvancedHMIControls.Pipe()
        Me.Pipe5 = New AdvancedHMIControls.Pipe()
        Me.BasicLabel1 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel2 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel3 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel7 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel4 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel5 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel6 = New AdvancedHMIControls.BasicLabel()
        Me.BasicIndicator1 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicIndicator2 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicIndicator3 = New AdvancedHMIControls.BasicIndicator()
        Me.BasicLabel8 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel9 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel10 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel11 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel12 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel13 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel14 = New AdvancedHMIControls.BasicLabel()
        Me.BasicLabel15 = New AdvancedHMIControls.BasicLabel()
        Me.Pipe6 = New AdvancedHMIControls.Pipe()
        Me.Pipe7 = New AdvancedHMIControls.Pipe()
        Me.BasicLabel17 = New AdvancedHMIControls.BasicLabel()
        Me.Pipe8 = New AdvancedHMIControls.Pipe()
        Me.BasicLabel16 = New AdvancedHMIControls.BasicLabel()
        Me.Pipe9 = New AdvancedHMIControls.Pipe()
        Me.BasicLabel18 = New AdvancedHMIControls.BasicLabel()
        Me.PilotLight5 = New AdvancedHMIControls.PilotLight()
        Me.PilotLight6 = New AdvancedHMIControls.PilotLight()
        Me.SoundPlayer1 = New AdvancedHMIControls.SoundPlayer()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarMeter1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SoundPlayer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        resources.ApplyResources(Me.PictureBox1, "PictureBox1")
        Me.PictureBox1.Image = Global.MfgControl.AdvancedHMI.My.Resources.Resources.AdvancedHMILogoBR
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Name = "Label1"
        '
        'WaterPump1
        '
        Me.WaterPump1.BackColor = System.Drawing.Color.Black
        Me.WaterPump1.ComComponent = Me.OpcDaCom1
        Me.WaterPump1.ForeColor = System.Drawing.Color.Green
        resources.ApplyResources(Me.WaterPump1, "WaterPump1")
        Me.WaterPump1.Name = "WaterPump1"
        Me.WaterPump1.PLCAddressText = ""
        Me.WaterPump1.PLCAddressValue = "B3:0/4"
        Me.WaterPump1.PLCAddressVisible = ""
        Me.WaterPump1.Tag = "PUMP"
        Me.WaterPump1.Value = False
        '
        'OpcDaCom1
        '
        Me.OpcDaCom1.DisableSubscriptions = False
        Me.OpcDaCom1.OPCGroup = ""
        Me.OpcDaCom1.OPCServer = "RsLinx OPC Server"
        Me.OpcDaCom1.OPCServerPath = "opcda://localhost"
        Me.OpcDaCom1.OPCTopic = "DIG TANK_ALARMS"
        Me.OpcDaCom1.PollRateOverride = 500
        Me.OpcDaCom1.SynchronizingObject = Me
        '
        'PilotLight1
        '
        Me.PilotLight1.BackColor = System.Drawing.Color.Black
        Me.PilotLight1.Blink = False
        Me.PilotLight1.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight1, "PilotLight1")
        Me.PilotLight1.ForeColor = System.Drawing.Color.Black
        Me.PilotLight1.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight1.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight1.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight1.Name = "PilotLight1"
        Me.PilotLight1.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight1.PLCAddressClick = "B3:3/0"
        Me.PilotLight1.PLCAddressText = ""
        Me.PilotLight1.PLCAddressValue = "B3:0/0"
        Me.PilotLight1.PLCAddressVisible = ""
        Me.PilotLight1.Tag = "LL_SWITCH"
        Me.PilotLight1.Value = False
        Me.PilotLight1.ValueToWrite = 0
        '
        'PilotLight2
        '
        Me.PilotLight2.Blink = False
        Me.PilotLight2.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight2, "PilotLight2")
        Me.PilotLight2.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight2.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Green
        Me.PilotLight2.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Green
        Me.PilotLight2.Name = "PilotLight2"
        Me.PilotLight2.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight2.PLCAddressClick = "B3:3/1"
        Me.PilotLight2.PLCAddressText = ""
        Me.PilotLight2.PLCAddressValue = "B3:0/1"
        Me.PilotLight2.PLCAddressVisible = ""
        Me.PilotLight2.Tag = "L_SWITCH"
        Me.PilotLight2.Value = False
        Me.PilotLight2.ValueToWrite = 0
        '
        'PilotLight3
        '
        Me.PilotLight3.Blink = False
        Me.PilotLight3.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight3, "PilotLight3")
        Me.PilotLight3.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight3.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Yellow
        Me.PilotLight3.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Yellow
        Me.PilotLight3.Name = "PilotLight3"
        Me.PilotLight3.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight3.PLCAddressClick = "B3:3/2"
        Me.PilotLight3.PLCAddressText = ""
        Me.PilotLight3.PLCAddressValue = "B3:0/2"
        Me.PilotLight3.PLCAddressVisible = ""
        Me.PilotLight3.Tag = "H_SWITCH"
        Me.PilotLight3.Value = False
        Me.PilotLight3.ValueToWrite = 0
        '
        'PilotLight4
        '
        Me.PilotLight4.BackColor = System.Drawing.Color.Black
        Me.PilotLight4.Blink = False
        Me.PilotLight4.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight4, "PilotLight4")
        Me.PilotLight4.ForeColor = System.Drawing.Color.Black
        Me.PilotLight4.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight4.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight4.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight4.Name = "PilotLight4"
        Me.PilotLight4.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight4.PLCAddressClick = "B3:3/3"
        Me.PilotLight4.PLCAddressText = ""
        Me.PilotLight4.PLCAddressValue = "B3:0/3"
        Me.PilotLight4.PLCAddressVisible = ""
        Me.PilotLight4.TabStop = False
        Me.PilotLight4.Tag = "HH_SWITCH"
        Me.PilotLight4.Value = False
        Me.PilotLight4.ValueToWrite = 0
        '
        'Tank1
        '
        Me.Tank1.BackColor = System.Drawing.Color.Black
        Me.Tank1.ComComponent = Me.OpcDaCom1
        Me.Tank1.ForeColor = System.Drawing.Color.Transparent
        Me.Tank1.HighlightColor = System.Drawing.Color.Black
        Me.Tank1.HighlightKeyCharacter = "!"
        Me.Tank1.KeypadText = Nothing
        resources.ApplyResources(Me.Tank1, "Tank1")
        Me.Tank1.MaxValue = 100
        Me.Tank1.MinValue = 0
        Me.Tank1.Name = "Tank1"
        Me.Tank1.NumericFormat = Nothing
        Me.Tank1.PLCAddressKeypad = ""
        Me.Tank1.PLCAddressText = ""
        Me.Tank1.PLCAddressValue = "N7:0"
        Me.Tank1.PLCAddressVisible = ""
        Me.Tank1.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Tank1.Tag = "WATER_LEVEL"
        Me.Tank1.TankContentColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Tank1.TextPrefix = Nothing
        Me.Tank1.TextSuffix = Nothing
        Me.Tank1.Value = 0!
        Me.Tank1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Pipe1
        '
        Me.Pipe1.ComComponent = Me.OpcDaCom1
        Me.Pipe1.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Elbow
        Me.Pipe1.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe1.HighlightColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Pipe1.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe1, "Pipe1")
        Me.Pipe1.KeypadText = Nothing
        Me.Pipe1.Name = "Pipe1"
        Me.Pipe1.NumericFormat = Nothing
        Me.Pipe1.PLCAddressKeypad = ""
        Me.Pipe1.PLCAddressRotate = ""
        Me.Pipe1.PLCAddressText = ""
        Me.Pipe1.PLCAddressVisible = ""
        Me.Pipe1.Rotation = System.Drawing.RotateFlipType.RotateNoneFlipXY
        Me.Pipe1.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe1.Tag = "VALVE"
        Me.Pipe1.TextPrefix = Nothing
        Me.Pipe1.TextSuffix = Nothing
        '
        'BarMeter1
        '
        Me.BarMeter1.ArrowColor = System.Drawing.Color.White
        Me.BarMeter1.ArrowWidth = 15
        Me.BarMeter1.BarHighAlarm_SetPoint = 85.0R
        Me.BarMeter1.BarHighWarningSetPoint = 50.0R
        Me.BarMeter1.BarLowSetPoint = 15.0R
        Me.BarMeter1.ComComponent = Me.OpcDaCom1
        Me.BarMeter1.HighlightColor = System.Drawing.Color.Red
        Me.BarMeter1.IniFileName = ""
        Me.BarMeter1.IniFileSection = Nothing
        resources.ApplyResources(Me.BarMeter1, "BarMeter1")
        Me.BarMeter1.Maximum = 100.0R
        Me.BarMeter1.Minimum = 0R
        Me.BarMeter1.Name = "BarMeter1"
        Me.BarMeter1.PLCAddressText = ""
        Me.BarMeter1.PLCAddressValue = CType(resources.GetObject("BarMeter1.PLCAddressValue"), MfgControl.AdvancedHMI.Drivers.PLCAddressItem)
        Me.BarMeter1.PLCAddressVisible = "N7:0"
        Me.BarMeter1.Tag = "WATER_LEVEL"
        Me.BarMeter1.Value = 0R
        '
        'Pipe3
        '
        Me.Pipe3.ComComponent = Me.OpcDaCom1
        Me.Pipe3.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Straight
        Me.Pipe3.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe3.HighlightColor = System.Drawing.Color.LimeGreen
        Me.Pipe3.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe3, "Pipe3")
        Me.Pipe3.KeypadText = "FLOWING"
        Me.Pipe3.Name = "Pipe3"
        Me.Pipe3.NumericFormat = Nothing
        Me.Pipe3.PLCAddressKeypad = "B3:0/4"
        Me.Pipe3.PLCAddressRotate = ""
        Me.Pipe3.PLCAddressText = ""
        Me.Pipe3.PLCAddressVisible = ""
        Me.Pipe3.Rotation = System.Drawing.RotateFlipType.Rotate180FlipY
        Me.Pipe3.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe3.TextPrefix = Nothing
        Me.Pipe3.TextSuffix = Nothing
        '
        'Pipe4
        '
        Me.Pipe4.ComComponent = Me.OpcDaCom1
        Me.Pipe4.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Tee
        Me.Pipe4.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe4.HighlightColor = System.Drawing.Color.Green
        Me.Pipe4.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe4, "Pipe4")
        Me.Pipe4.KeypadText = Nothing
        Me.Pipe4.Name = "Pipe4"
        Me.Pipe4.NumericFormat = Nothing
        Me.Pipe4.PLCAddressKeypad = ""
        Me.Pipe4.PLCAddressRotate = ""
        Me.Pipe4.PLCAddressText = ""
        Me.Pipe4.PLCAddressVisible = ""
        Me.Pipe4.Rotation = System.Drawing.RotateFlipType.Rotate180FlipY
        Me.Pipe4.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe4.TextPrefix = Nothing
        Me.Pipe4.TextSuffix = Nothing
        '
        'Pipe2
        '
        Me.Pipe2.ComComponent = Me.OpcDaCom1
        Me.Pipe2.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Straight
        Me.Pipe2.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe2.HighlightColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Pipe2.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe2, "Pipe2")
        Me.Pipe2.KeypadText = Nothing
        Me.Pipe2.Name = "Pipe2"
        Me.Pipe2.NumericFormat = Nothing
        Me.Pipe2.PLCAddressKeypad = ""
        Me.Pipe2.PLCAddressRotate = ""
        Me.Pipe2.PLCAddressText = ""
        Me.Pipe2.PLCAddressVisible = ""
        Me.Pipe2.Rotation = System.Drawing.RotateFlipType.Rotate270FlipY
        Me.Pipe2.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe2.Tag = "PIPE"
        Me.Pipe2.TextPrefix = Nothing
        Me.Pipe2.TextSuffix = Nothing
        '
        'Pipe5
        '
        Me.Pipe5.ComComponent = Me.OpcDaCom1
        Me.Pipe5.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Straight
        Me.Pipe5.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe5.HighlightColor = System.Drawing.Color.Green
        Me.Pipe5.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe5, "Pipe5")
        Me.Pipe5.KeypadText = Nothing
        Me.Pipe5.Name = "Pipe5"
        Me.Pipe5.NumericFormat = Nothing
        Me.Pipe5.PLCAddressKeypad = ""
        Me.Pipe5.PLCAddressRotate = ""
        Me.Pipe5.PLCAddressText = ""
        Me.Pipe5.PLCAddressVisible = ""
        Me.Pipe5.Rotation = System.Drawing.RotateFlipType.Rotate180FlipY
        Me.Pipe5.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe5.Tag = "VALVE"
        Me.Pipe5.TextPrefix = Nothing
        Me.Pipe5.TextSuffix = Nothing
        '
        'BasicLabel1
        '
        resources.ApplyResources(Me.BasicLabel1, "BasicLabel1")
        Me.BasicLabel1.BackColor = System.Drawing.Color.Black
        Me.BasicLabel1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.OnOff
        Me.BasicLabel1.ComComponent = Me.OpcDaCom1
        Me.BasicLabel1.DisplayAsTime = False
        Me.BasicLabel1.ForeColor = System.Drawing.Color.White
        Me.BasicLabel1.Highlight = False
        Me.BasicLabel1.HighlightColor = System.Drawing.Color.Black
        Me.BasicLabel1.HighlightForeColor = System.Drawing.Color.Black
        Me.BasicLabel1.HighlightKeyCharacter = "!"
        Me.BasicLabel1.InterpretValueAsBCD = False
        Me.BasicLabel1.KeypadAlphaNumeric = False
        Me.BasicLabel1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel1.KeypadFontColor = System.Drawing.Color.Green
        Me.BasicLabel1.KeypadMaxValue = 0R
        Me.BasicLabel1.KeypadMinValue = 0R
        Me.BasicLabel1.KeypadScaleFactor = 1.0R
        Me.BasicLabel1.KeypadShowCurrentValue = True
        Me.BasicLabel1.KeypadText = Nothing
        Me.BasicLabel1.KeypadWidth = 300
        Me.BasicLabel1.Name = "BasicLabel1"
        Me.BasicLabel1.NumericFormat = Nothing
        Me.BasicLabel1.PLCAddressKeypad = ""
        Me.BasicLabel1.PollRate = 0
        Me.BasicLabel1.Value = "DISCHARGE VALVE"
        Me.BasicLabel1.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel1.ValueLeftPadLength = 0
        Me.BasicLabel1.ValuePrefix = Nothing
        Me.BasicLabel1.ValueScaleFactor = 1.0R
        Me.BasicLabel1.ValueSuffix = Nothing
        Me.BasicLabel1.ValueToSubtractFrom = 0!
        '
        'BasicLabel2
        '
        resources.ApplyResources(Me.BasicLabel2, "BasicLabel2")
        Me.BasicLabel2.BackColor = System.Drawing.Color.Black
        Me.BasicLabel2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel2.ComComponent = Me.OpcDaCom1
        Me.BasicLabel2.DisplayAsTime = False
        Me.BasicLabel2.ForeColor = System.Drawing.Color.White
        Me.BasicLabel2.Highlight = False
        Me.BasicLabel2.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel2.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel2.HighlightKeyCharacter = "!"
        Me.BasicLabel2.InterpretValueAsBCD = False
        Me.BasicLabel2.KeypadAlphaNumeric = False
        Me.BasicLabel2.KeypadFont = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.BasicLabel2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel2.KeypadMaxValue = 0R
        Me.BasicLabel2.KeypadMinValue = 0R
        Me.BasicLabel2.KeypadScaleFactor = 1.0R
        Me.BasicLabel2.KeypadShowCurrentValue = False
        Me.BasicLabel2.KeypadText = Nothing
        Me.BasicLabel2.KeypadWidth = 300
        Me.BasicLabel2.Name = "BasicLabel2"
        Me.BasicLabel2.NumericFormat = Nothing
        Me.BasicLabel2.PLCAddressKeypad = ""
        Me.BasicLabel2.PollRate = 0
        Me.BasicLabel2.Value = "WATER PUMP"
        Me.BasicLabel2.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel2.ValueLeftPadLength = 0
        Me.BasicLabel2.ValuePrefix = Nothing
        Me.BasicLabel2.ValueScaleFactor = 1.0R
        Me.BasicLabel2.ValueSuffix = Nothing
        Me.BasicLabel2.ValueToSubtractFrom = 0!
        '
        'BasicLabel3
        '
        resources.ApplyResources(Me.BasicLabel3, "BasicLabel3")
        Me.BasicLabel3.BackColor = System.Drawing.Color.Gray
        Me.BasicLabel3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel3.ComComponent = Me.OpcDaCom1
        Me.BasicLabel3.DisplayAsTime = False
        Me.BasicLabel3.ForeColor = System.Drawing.Color.White
        Me.BasicLabel3.Highlight = False
        Me.BasicLabel3.HighlightColor = System.Drawing.Color.Transparent
        Me.BasicLabel3.HighlightForeColor = System.Drawing.Color.Transparent
        Me.BasicLabel3.HighlightKeyCharacter = "!"
        Me.BasicLabel3.InterpretValueAsBCD = False
        Me.BasicLabel3.KeypadAlphaNumeric = False
        Me.BasicLabel3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel3.KeypadMaxValue = 0R
        Me.BasicLabel3.KeypadMinValue = 0R
        Me.BasicLabel3.KeypadScaleFactor = 1.0R
        Me.BasicLabel3.KeypadShowCurrentValue = False
        Me.BasicLabel3.KeypadText = Nothing
        Me.BasicLabel3.KeypadWidth = 300
        Me.BasicLabel3.Name = "BasicLabel3"
        Me.BasicLabel3.NumericFormat = Nothing
        Me.BasicLabel3.PLCAddressKeypad = ""
        Me.BasicLabel3.PollRate = 0
        Me.BasicLabel3.Value = "TANK"
        Me.BasicLabel3.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel3.ValueLeftPadLength = 0
        Me.BasicLabel3.ValuePrefix = Nothing
        Me.BasicLabel3.ValueScaleFactor = 1.0R
        Me.BasicLabel3.ValueSuffix = Nothing
        Me.BasicLabel3.ValueToSubtractFrom = 0!
        '
        'BasicLabel7
        '
        resources.ApplyResources(Me.BasicLabel7, "BasicLabel7")
        Me.BasicLabel7.BackColor = System.Drawing.Color.Black
        Me.BasicLabel7.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel7.ComComponent = Me.OpcDaCom1
        Me.BasicLabel7.DisplayAsTime = False
        Me.BasicLabel7.ForeColor = System.Drawing.Color.White
        Me.BasicLabel7.Highlight = False
        Me.BasicLabel7.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel7.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel7.HighlightKeyCharacter = "!"
        Me.BasicLabel7.InterpretValueAsBCD = False
        Me.BasicLabel7.KeypadAlphaNumeric = False
        Me.BasicLabel7.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel7.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel7.KeypadMaxValue = 0R
        Me.BasicLabel7.KeypadMinValue = 0R
        Me.BasicLabel7.KeypadScaleFactor = 1.0R
        Me.BasicLabel7.KeypadShowCurrentValue = False
        Me.BasicLabel7.KeypadText = Nothing
        Me.BasicLabel7.KeypadWidth = 300
        Me.BasicLabel7.Name = "BasicLabel7"
        Me.BasicLabel7.NumericFormat = Nothing
        Me.BasicLabel7.PLCAddressKeypad = ""
        Me.BasicLabel7.PollRate = 0
        Me.BasicLabel7.Value = "LOW-LOW"
        Me.BasicLabel7.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel7.ValueLeftPadLength = 0
        Me.BasicLabel7.ValuePrefix = Nothing
        Me.BasicLabel7.ValueScaleFactor = 1.0R
        Me.BasicLabel7.ValueSuffix = Nothing
        Me.BasicLabel7.ValueToSubtractFrom = 0!
        '
        'BasicLabel4
        '
        resources.ApplyResources(Me.BasicLabel4, "BasicLabel4")
        Me.BasicLabel4.BackColor = System.Drawing.Color.Black
        Me.BasicLabel4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel4.ComComponent = Me.OpcDaCom1
        Me.BasicLabel4.DisplayAsTime = False
        Me.BasicLabel4.ForeColor = System.Drawing.Color.White
        Me.BasicLabel4.Highlight = False
        Me.BasicLabel4.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel4.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel4.HighlightKeyCharacter = "!"
        Me.BasicLabel4.InterpretValueAsBCD = False
        Me.BasicLabel4.KeypadAlphaNumeric = False
        Me.BasicLabel4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel4.KeypadMaxValue = 0R
        Me.BasicLabel4.KeypadMinValue = 0R
        Me.BasicLabel4.KeypadScaleFactor = 1.0R
        Me.BasicLabel4.KeypadShowCurrentValue = False
        Me.BasicLabel4.KeypadText = Nothing
        Me.BasicLabel4.KeypadWidth = 300
        Me.BasicLabel4.Name = "BasicLabel4"
        Me.BasicLabel4.NumericFormat = Nothing
        Me.BasicLabel4.PLCAddressKeypad = ""
        Me.BasicLabel4.PollRate = 0
        Me.BasicLabel4.Value = "HIGH"
        Me.BasicLabel4.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel4.ValueLeftPadLength = 0
        Me.BasicLabel4.ValuePrefix = Nothing
        Me.BasicLabel4.ValueScaleFactor = 1.0R
        Me.BasicLabel4.ValueSuffix = Nothing
        Me.BasicLabel4.ValueToSubtractFrom = 0!
        '
        'BasicLabel5
        '
        resources.ApplyResources(Me.BasicLabel5, "BasicLabel5")
        Me.BasicLabel5.BackColor = System.Drawing.Color.Black
        Me.BasicLabel5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel5.ComComponent = Me.OpcDaCom1
        Me.BasicLabel5.DisplayAsTime = False
        Me.BasicLabel5.ForeColor = System.Drawing.Color.White
        Me.BasicLabel5.Highlight = False
        Me.BasicLabel5.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel5.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel5.HighlightKeyCharacter = "!"
        Me.BasicLabel5.InterpretValueAsBCD = False
        Me.BasicLabel5.KeypadAlphaNumeric = False
        Me.BasicLabel5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel5.KeypadMaxValue = 0R
        Me.BasicLabel5.KeypadMinValue = 0R
        Me.BasicLabel5.KeypadScaleFactor = 1.0R
        Me.BasicLabel5.KeypadShowCurrentValue = False
        Me.BasicLabel5.KeypadText = Nothing
        Me.BasicLabel5.KeypadWidth = 300
        Me.BasicLabel5.Name = "BasicLabel5"
        Me.BasicLabel5.NumericFormat = Nothing
        Me.BasicLabel5.PLCAddressKeypad = ""
        Me.BasicLabel5.PollRate = 0
        Me.BasicLabel5.Value = "HIGH-HIGH"
        Me.BasicLabel5.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel5.ValueLeftPadLength = 0
        Me.BasicLabel5.ValuePrefix = Nothing
        Me.BasicLabel5.ValueScaleFactor = 1.0R
        Me.BasicLabel5.ValueSuffix = Nothing
        Me.BasicLabel5.ValueToSubtractFrom = 0!
        '
        'BasicLabel6
        '
        resources.ApplyResources(Me.BasicLabel6, "BasicLabel6")
        Me.BasicLabel6.BackColor = System.Drawing.Color.Black
        Me.BasicLabel6.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel6.ComComponent = Me.OpcDaCom1
        Me.BasicLabel6.DisplayAsTime = False
        Me.BasicLabel6.ForeColor = System.Drawing.Color.White
        Me.BasicLabel6.Highlight = False
        Me.BasicLabel6.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel6.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel6.HighlightKeyCharacter = "!"
        Me.BasicLabel6.InterpretValueAsBCD = False
        Me.BasicLabel6.KeypadAlphaNumeric = False
        Me.BasicLabel6.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel6.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel6.KeypadMaxValue = 0R
        Me.BasicLabel6.KeypadMinValue = 0R
        Me.BasicLabel6.KeypadScaleFactor = 1.0R
        Me.BasicLabel6.KeypadShowCurrentValue = False
        Me.BasicLabel6.KeypadText = Nothing
        Me.BasicLabel6.KeypadWidth = 300
        Me.BasicLabel6.Name = "BasicLabel6"
        Me.BasicLabel6.NumericFormat = Nothing
        Me.BasicLabel6.PLCAddressKeypad = ""
        Me.BasicLabel6.PollRate = 0
        Me.BasicLabel6.Value = "LOW"
        Me.BasicLabel6.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel6.ValueLeftPadLength = 0
        Me.BasicLabel6.ValuePrefix = Nothing
        Me.BasicLabel6.ValueScaleFactor = 1.0R
        Me.BasicLabel6.ValueSuffix = Nothing
        Me.BasicLabel6.ValueToSubtractFrom = 0!
        '
        'BasicIndicator1
        '
        Me.BasicIndicator1.Color1 = System.Drawing.Color.DarkGray
        Me.BasicIndicator1.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator1.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator1.ComComponent = Me.OpcDaCom1
        Me.BasicIndicator1.Cursor = System.Windows.Forms.Cursors.Default
        Me.BasicIndicator1.ForeColor = System.Drawing.Color.DarkGray
        resources.ApplyResources(Me.BasicIndicator1, "BasicIndicator1")
        Me.BasicIndicator1.Name = "BasicIndicator1"
        Me.BasicIndicator1.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator1.OutlineWidth = 1
        Me.BasicIndicator1.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator1.PLCAddressClick = "B3:1/5"
        Me.BasicIndicator1.PLCAddressSelectColor3 = "B3:1/5"
        Me.BasicIndicator1.SelectColor2 = False
        Me.BasicIndicator1.SelectColor3 = False
        Me.BasicIndicator1.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator1.Tag = "HH_BLINK"
        '
        'BasicIndicator2
        '
        Me.BasicIndicator2.BackColor = System.Drawing.Color.Black
        Me.BasicIndicator2.Color1 = System.Drawing.Color.DarkGray
        Me.BasicIndicator2.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator2.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator2.ComComponent = Me.OpcDaCom1
        Me.BasicIndicator2.ForeColor = System.Drawing.Color.DarkGray
        resources.ApplyResources(Me.BasicIndicator2, "BasicIndicator2")
        Me.BasicIndicator2.Name = "BasicIndicator2"
        Me.BasicIndicator2.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator2.OutlineWidth = 1
        Me.BasicIndicator2.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator2.PLCAddressClick = "B3:0/15"
        Me.BasicIndicator2.PLCAddressSelectColor3 = "B3:0/15"
        Me.BasicIndicator2.SelectColor2 = False
        Me.BasicIndicator2.SelectColor3 = False
        Me.BasicIndicator2.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator2.Tag = "LL_BLINK"
        '
        'BasicIndicator3
        '
        Me.BasicIndicator3.Color1 = System.Drawing.Color.DarkGray
        Me.BasicIndicator3.Color2 = System.Drawing.Color.Green
        Me.BasicIndicator3.Color3 = System.Drawing.Color.Red
        Me.BasicIndicator3.ComComponent = Me.OpcDaCom1
        Me.BasicIndicator3.ForeColor = System.Drawing.Color.DarkGray
        resources.ApplyResources(Me.BasicIndicator3, "BasicIndicator3")
        Me.BasicIndicator3.Name = "BasicIndicator3"
        Me.BasicIndicator3.OutlineColor = System.Drawing.Color.Transparent
        Me.BasicIndicator3.OutlineWidth = 1
        Me.BasicIndicator3.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.BasicIndicator3.PLCAddressClick = "B3:1/7"
        Me.BasicIndicator3.PLCAddressSelectColor2 = "B3:1/7"
        Me.BasicIndicator3.SelectColor2 = False
        Me.BasicIndicator3.SelectColor3 = False
        Me.BasicIndicator3.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.BasicIndicator3.Tag = "NORMAL"
        '
        'BasicLabel8
        '
        resources.ApplyResources(Me.BasicLabel8, "BasicLabel8")
        Me.BasicLabel8.BackColor = System.Drawing.Color.Black
        Me.BasicLabel8.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel8.ComComponent = Me.OpcDaCom1
        Me.BasicLabel8.DisplayAsTime = False
        Me.BasicLabel8.ForeColor = System.Drawing.Color.White
        Me.BasicLabel8.Highlight = False
        Me.BasicLabel8.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel8.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel8.HighlightKeyCharacter = "!"
        Me.BasicLabel8.InterpretValueAsBCD = False
        Me.BasicLabel8.KeypadAlphaNumeric = False
        Me.BasicLabel8.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel8.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel8.KeypadMaxValue = 0R
        Me.BasicLabel8.KeypadMinValue = 0R
        Me.BasicLabel8.KeypadScaleFactor = 1.0R
        Me.BasicLabel8.KeypadShowCurrentValue = False
        Me.BasicLabel8.KeypadText = Nothing
        Me.BasicLabel8.KeypadWidth = 300
        Me.BasicLabel8.Name = "BasicLabel8"
        Me.BasicLabel8.NumericFormat = Nothing
        Me.BasicLabel8.PLCAddressKeypad = ""
        Me.BasicLabel8.PollRate = 0
        Me.BasicLabel8.Value = "LOW-LOW"
        Me.BasicLabel8.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel8.ValueLeftPadLength = 0
        Me.BasicLabel8.ValuePrefix = Nothing
        Me.BasicLabel8.ValueScaleFactor = 1.0R
        Me.BasicLabel8.ValueSuffix = Nothing
        Me.BasicLabel8.ValueToSubtractFrom = 0!
        '
        'BasicLabel9
        '
        resources.ApplyResources(Me.BasicLabel9, "BasicLabel9")
        Me.BasicLabel9.BackColor = System.Drawing.Color.Black
        Me.BasicLabel9.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel9.ComComponent = Me.OpcDaCom1
        Me.BasicLabel9.DisplayAsTime = False
        Me.BasicLabel9.ForeColor = System.Drawing.Color.White
        Me.BasicLabel9.Highlight = False
        Me.BasicLabel9.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel9.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel9.HighlightKeyCharacter = "!"
        Me.BasicLabel9.InterpretValueAsBCD = False
        Me.BasicLabel9.KeypadAlphaNumeric = False
        Me.BasicLabel9.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel9.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel9.KeypadMaxValue = 0R
        Me.BasicLabel9.KeypadMinValue = 0R
        Me.BasicLabel9.KeypadScaleFactor = 1.0R
        Me.BasicLabel9.KeypadShowCurrentValue = False
        Me.BasicLabel9.KeypadText = Nothing
        Me.BasicLabel9.KeypadWidth = 300
        Me.BasicLabel9.Name = "BasicLabel9"
        Me.BasicLabel9.NumericFormat = Nothing
        Me.BasicLabel9.PLCAddressKeypad = ""
        Me.BasicLabel9.PollRate = 0
        Me.BasicLabel9.Value = "HIGH-HIGH"
        Me.BasicLabel9.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel9.ValueLeftPadLength = 0
        Me.BasicLabel9.ValuePrefix = Nothing
        Me.BasicLabel9.ValueScaleFactor = 1.0R
        Me.BasicLabel9.ValueSuffix = Nothing
        Me.BasicLabel9.ValueToSubtractFrom = 0!
        '
        'BasicLabel10
        '
        resources.ApplyResources(Me.BasicLabel10, "BasicLabel10")
        Me.BasicLabel10.BackColor = System.Drawing.Color.Black
        Me.BasicLabel10.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel10.ComComponent = Me.OpcDaCom1
        Me.BasicLabel10.DisplayAsTime = False
        Me.BasicLabel10.ForeColor = System.Drawing.Color.White
        Me.BasicLabel10.Highlight = False
        Me.BasicLabel10.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel10.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel10.HighlightKeyCharacter = "!"
        Me.BasicLabel10.InterpretValueAsBCD = False
        Me.BasicLabel10.KeypadAlphaNumeric = False
        Me.BasicLabel10.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel10.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel10.KeypadMaxValue = 0R
        Me.BasicLabel10.KeypadMinValue = 0R
        Me.BasicLabel10.KeypadScaleFactor = 1.0R
        Me.BasicLabel10.KeypadShowCurrentValue = False
        Me.BasicLabel10.KeypadText = Nothing
        Me.BasicLabel10.KeypadWidth = 300
        Me.BasicLabel10.Name = "BasicLabel10"
        Me.BasicLabel10.NumericFormat = Nothing
        Me.BasicLabel10.PLCAddressKeypad = ""
        Me.BasicLabel10.PollRate = 0
        Me.BasicLabel10.Tag = "NORMAL"
        Me.BasicLabel10.Value = "RUNNING"
        Me.BasicLabel10.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel10.ValueLeftPadLength = 0
        Me.BasicLabel10.ValuePrefix = Nothing
        Me.BasicLabel10.ValueScaleFactor = 1.0R
        Me.BasicLabel10.ValueSuffix = Nothing
        Me.BasicLabel10.ValueToSubtractFrom = 0!
        '
        'BasicLabel11
        '
        Me.BasicLabel11.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel11.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel11.ComComponent = Me.OpcDaCom1
        Me.BasicLabel11.DisplayAsTime = False
        Me.BasicLabel11.ForeColor = System.Drawing.Color.White
        Me.BasicLabel11.Highlight = False
        Me.BasicLabel11.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel11.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel11.HighlightKeyCharacter = "!"
        Me.BasicLabel11.InterpretValueAsBCD = False
        Me.BasicLabel11.KeypadAlphaNumeric = False
        Me.BasicLabel11.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel11.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel11.KeypadMaxValue = 0R
        Me.BasicLabel11.KeypadMinValue = 0R
        Me.BasicLabel11.KeypadScaleFactor = 1.0R
        Me.BasicLabel11.KeypadShowCurrentValue = False
        Me.BasicLabel11.KeypadText = Nothing
        Me.BasicLabel11.KeypadWidth = 300
        resources.ApplyResources(Me.BasicLabel11, "BasicLabel11")
        Me.BasicLabel11.Name = "BasicLabel11"
        Me.BasicLabel11.NumericFormat = Nothing
        Me.BasicLabel11.PLCAddressKeypad = ""
        Me.BasicLabel11.PLCAddressValue = "B3:0/4"
        Me.BasicLabel11.PLCAddressVisible = "B3:0/4"
        Me.BasicLabel11.PollRate = 0
        Me.BasicLabel11.Value = ""
        Me.BasicLabel11.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel11.ValueLeftPadLength = 0
        Me.BasicLabel11.ValuePrefix = Nothing
        Me.BasicLabel11.ValueScaleFactor = 1.0R
        Me.BasicLabel11.ValueSuffix = Nothing
        Me.BasicLabel11.ValueToSubtractFrom = 0!
        '
        'BasicLabel12
        '
        Me.BasicLabel12.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel12.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel12.ComComponent = Me.OpcDaCom1
        Me.BasicLabel12.DisplayAsTime = False
        Me.BasicLabel12.ForeColor = System.Drawing.Color.White
        Me.BasicLabel12.Highlight = False
        Me.BasicLabel12.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel12.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel12.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel12, "BasicLabel12")
        Me.BasicLabel12.InterpretValueAsBCD = False
        Me.BasicLabel12.KeypadAlphaNumeric = False
        Me.BasicLabel12.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel12.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel12.KeypadMaxValue = 0R
        Me.BasicLabel12.KeypadMinValue = 0R
        Me.BasicLabel12.KeypadScaleFactor = 1.0R
        Me.BasicLabel12.KeypadShowCurrentValue = False
        Me.BasicLabel12.KeypadText = Nothing
        Me.BasicLabel12.KeypadWidth = 300
        Me.BasicLabel12.Name = "BasicLabel12"
        Me.BasicLabel12.NumericFormat = Nothing
        Me.BasicLabel12.PLCAddressKeypad = ""
        Me.BasicLabel12.PLCAddressValue = "B3:0/5"
        Me.BasicLabel12.PLCAddressVisible = "B3:0/5"
        Me.BasicLabel12.PollRate = 0
        Me.BasicLabel12.Value = ""
        Me.BasicLabel12.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel12.ValueLeftPadLength = 0
        Me.BasicLabel12.ValuePrefix = Nothing
        Me.BasicLabel12.ValueScaleFactor = 1.0R
        Me.BasicLabel12.ValueSuffix = Nothing
        Me.BasicLabel12.ValueToSubtractFrom = 0!
        '
        'BasicLabel13
        '
        Me.BasicLabel13.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel13.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel13.ComComponent = Me.OpcDaCom1
        Me.BasicLabel13.DisplayAsTime = False
        Me.BasicLabel13.ForeColor = System.Drawing.Color.White
        Me.BasicLabel13.Highlight = False
        Me.BasicLabel13.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel13.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel13.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel13, "BasicLabel13")
        Me.BasicLabel13.InterpretValueAsBCD = False
        Me.BasicLabel13.KeypadAlphaNumeric = False
        Me.BasicLabel13.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel13.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel13.KeypadMaxValue = 0R
        Me.BasicLabel13.KeypadMinValue = 0R
        Me.BasicLabel13.KeypadScaleFactor = 1.0R
        Me.BasicLabel13.KeypadShowCurrentValue = False
        Me.BasicLabel13.KeypadText = Nothing
        Me.BasicLabel13.KeypadWidth = 300
        Me.BasicLabel13.Name = "BasicLabel13"
        Me.BasicLabel13.NumericFormat = Nothing
        Me.BasicLabel13.PLCAddressKeypad = ""
        Me.BasicLabel13.PLCAddressValue = "B3:2/2"
        Me.BasicLabel13.PLCAddressVisible = "B3:2/2"
        Me.BasicLabel13.PollRate = 0
        Me.BasicLabel13.Value = ""
        Me.BasicLabel13.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel13.ValueLeftPadLength = 0
        Me.BasicLabel13.ValuePrefix = Nothing
        Me.BasicLabel13.ValueScaleFactor = 1.0R
        Me.BasicLabel13.ValueSuffix = Nothing
        Me.BasicLabel13.ValueToSubtractFrom = 0!
        '
        'BasicLabel14
        '
        Me.BasicLabel14.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel14.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel14.ComComponent = Me.OpcDaCom1
        Me.BasicLabel14.DisplayAsTime = False
        Me.BasicLabel14.ForeColor = System.Drawing.Color.White
        Me.BasicLabel14.Highlight = False
        Me.BasicLabel14.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel14.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel14.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel14, "BasicLabel14")
        Me.BasicLabel14.InterpretValueAsBCD = False
        Me.BasicLabel14.KeypadAlphaNumeric = False
        Me.BasicLabel14.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel14.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel14.KeypadMaxValue = 0R
        Me.BasicLabel14.KeypadMinValue = 0R
        Me.BasicLabel14.KeypadScaleFactor = 1.0R
        Me.BasicLabel14.KeypadShowCurrentValue = False
        Me.BasicLabel14.KeypadText = Nothing
        Me.BasicLabel14.KeypadWidth = 300
        Me.BasicLabel14.Name = "BasicLabel14"
        Me.BasicLabel14.NumericFormat = Nothing
        Me.BasicLabel14.PLCAddressKeypad = ""
        Me.BasicLabel14.PLCAddressValue = "B3:0/5"
        Me.BasicLabel14.PLCAddressVisible = "B3:0/5"
        Me.BasicLabel14.PollRate = 0
        Me.BasicLabel14.Value = ""
        Me.BasicLabel14.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel14.ValueLeftPadLength = 0
        Me.BasicLabel14.ValuePrefix = Nothing
        Me.BasicLabel14.ValueScaleFactor = 1.0R
        Me.BasicLabel14.ValueSuffix = Nothing
        Me.BasicLabel14.ValueToSubtractFrom = 0!
        '
        'BasicLabel15
        '
        Me.BasicLabel15.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel15.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel15.ComComponent = Me.OpcDaCom1
        Me.BasicLabel15.DisplayAsTime = False
        Me.BasicLabel15.ForeColor = System.Drawing.Color.White
        Me.BasicLabel15.Highlight = False
        Me.BasicLabel15.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel15.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel15.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel15, "BasicLabel15")
        Me.BasicLabel15.InterpretValueAsBCD = False
        Me.BasicLabel15.KeypadAlphaNumeric = False
        Me.BasicLabel15.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel15.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel15.KeypadMaxValue = 0R
        Me.BasicLabel15.KeypadMinValue = 0R
        Me.BasicLabel15.KeypadScaleFactor = 1.0R
        Me.BasicLabel15.KeypadShowCurrentValue = False
        Me.BasicLabel15.KeypadText = Nothing
        Me.BasicLabel15.KeypadWidth = 300
        Me.BasicLabel15.Name = "BasicLabel15"
        Me.BasicLabel15.NumericFormat = Nothing
        Me.BasicLabel15.PLCAddressKeypad = ""
        Me.BasicLabel15.PLCAddressValue = "B3:0/4"
        Me.BasicLabel15.PLCAddressVisible = "B3:0/4"
        Me.BasicLabel15.PollRate = 0
        Me.BasicLabel15.Value = ""
        Me.BasicLabel15.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel15.ValueLeftPadLength = 0
        Me.BasicLabel15.ValuePrefix = Nothing
        Me.BasicLabel15.ValueScaleFactor = 1.0R
        Me.BasicLabel15.ValueSuffix = Nothing
        Me.BasicLabel15.ValueToSubtractFrom = 0!
        '
        'Pipe6
        '
        Me.Pipe6.ComComponent = Me.OpcDaCom1
        Me.Pipe6.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Straight
        Me.Pipe6.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe6.HighlightColor = System.Drawing.Color.LimeGreen
        Me.Pipe6.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe6, "Pipe6")
        Me.Pipe6.KeypadText = "FLOWING"
        Me.Pipe6.Name = "Pipe6"
        Me.Pipe6.NumericFormat = Nothing
        Me.Pipe6.PLCAddressKeypad = "B3:0/4"
        Me.Pipe6.PLCAddressRotate = ""
        Me.Pipe6.PLCAddressText = ""
        Me.Pipe6.PLCAddressVisible = ""
        Me.Pipe6.Rotation = System.Drawing.RotateFlipType.Rotate180FlipY
        Me.Pipe6.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe6.TextPrefix = Nothing
        Me.Pipe6.TextSuffix = Nothing
        '
        'Pipe7
        '
        Me.Pipe7.ComComponent = Me.OpcDaCom1
        Me.Pipe7.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Elbow
        Me.Pipe7.ForeColor = System.Drawing.Color.White
        Me.Pipe7.HighlightColor = System.Drawing.Color.Red
        Me.Pipe7.HighlightKeyCharacter = "!"
        Me.Pipe7.KeypadText = Nothing
        resources.ApplyResources(Me.Pipe7, "Pipe7")
        Me.Pipe7.Name = "Pipe7"
        Me.Pipe7.NumericFormat = Nothing
        Me.Pipe7.PLCAddressKeypad = ""
        Me.Pipe7.PLCAddressRotate = ""
        Me.Pipe7.PLCAddressText = ""
        Me.Pipe7.PLCAddressVisible = ""
        Me.Pipe7.Rotation = System.Drawing.RotateFlipType.Rotate270FlipXY
        Me.Pipe7.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe7.TextPrefix = Nothing
        Me.Pipe7.TextSuffix = Nothing
        '
        'BasicLabel17
        '
        Me.BasicLabel17.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel17.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel17.ComComponent = Me.OpcDaCom1
        Me.BasicLabel17.DisplayAsTime = False
        Me.BasicLabel17.ForeColor = System.Drawing.Color.White
        Me.BasicLabel17.Highlight = False
        Me.BasicLabel17.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel17.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel17.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel17, "BasicLabel17")
        Me.BasicLabel17.InterpretValueAsBCD = False
        Me.BasicLabel17.KeypadAlphaNumeric = False
        Me.BasicLabel17.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel17.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel17.KeypadMaxValue = 0R
        Me.BasicLabel17.KeypadMinValue = 0R
        Me.BasicLabel17.KeypadScaleFactor = 1.0R
        Me.BasicLabel17.KeypadShowCurrentValue = False
        Me.BasicLabel17.KeypadText = Nothing
        Me.BasicLabel17.KeypadWidth = 300
        Me.BasicLabel17.Name = "BasicLabel17"
        Me.BasicLabel17.NumericFormat = Nothing
        Me.BasicLabel17.PLCAddressKeypad = ""
        Me.BasicLabel17.PLCAddressValue = "B3:0/4"
        Me.BasicLabel17.PLCAddressVisible = "B3:0/4"
        Me.BasicLabel17.PollRate = 0
        Me.BasicLabel17.Value = ""
        Me.BasicLabel17.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel17.ValueLeftPadLength = 0
        Me.BasicLabel17.ValuePrefix = Nothing
        Me.BasicLabel17.ValueScaleFactor = 1.0R
        Me.BasicLabel17.ValueSuffix = Nothing
        Me.BasicLabel17.ValueToSubtractFrom = 0!
        '
        'Pipe8
        '
        Me.Pipe8.ComComponent = Me.OpcDaCom1
        Me.Pipe8.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Straight
        Me.Pipe8.ForeColor = System.Drawing.Color.Transparent
        Me.Pipe8.HighlightColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Pipe8.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.Pipe8, "Pipe8")
        Me.Pipe8.KeypadText = Nothing
        Me.Pipe8.Name = "Pipe8"
        Me.Pipe8.NumericFormat = Nothing
        Me.Pipe8.PLCAddressKeypad = ""
        Me.Pipe8.PLCAddressRotate = ""
        Me.Pipe8.PLCAddressText = ""
        Me.Pipe8.PLCAddressVisible = ""
        Me.Pipe8.Rotation = System.Drawing.RotateFlipType.Rotate270FlipY
        Me.Pipe8.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe8.Tag = "PIPE"
        Me.Pipe8.TextPrefix = Nothing
        Me.Pipe8.TextSuffix = Nothing
        '
        'BasicLabel16
        '
        Me.BasicLabel16.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel16.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel16.ComComponent = Me.OpcDaCom1
        Me.BasicLabel16.DisplayAsTime = False
        Me.BasicLabel16.ForeColor = System.Drawing.Color.White
        Me.BasicLabel16.Highlight = False
        Me.BasicLabel16.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel16.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel16.HighlightKeyCharacter = "!"
        resources.ApplyResources(Me.BasicLabel16, "BasicLabel16")
        Me.BasicLabel16.InterpretValueAsBCD = False
        Me.BasicLabel16.KeypadAlphaNumeric = False
        Me.BasicLabel16.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.BasicLabel16.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel16.KeypadMaxValue = 0R
        Me.BasicLabel16.KeypadMinValue = 0R
        Me.BasicLabel16.KeypadScaleFactor = 1.0R
        Me.BasicLabel16.KeypadShowCurrentValue = False
        Me.BasicLabel16.KeypadText = Nothing
        Me.BasicLabel16.KeypadWidth = 300
        Me.BasicLabel16.Name = "BasicLabel16"
        Me.BasicLabel16.NumericFormat = Nothing
        Me.BasicLabel16.PLCAddressKeypad = ""
        Me.BasicLabel16.PollRate = 0
        Me.BasicLabel16.Value = ""
        Me.BasicLabel16.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel16.ValueLeftPadLength = 0
        Me.BasicLabel16.ValuePrefix = Nothing
        Me.BasicLabel16.ValueScaleFactor = 1.0R
        Me.BasicLabel16.ValueSuffix = Nothing
        Me.BasicLabel16.ValueToSubtractFrom = 0!
        '
        'Pipe9
        '
        Me.Pipe9.ComComponent = Me.OpcDaCom1
        Me.Pipe9.Fitting = MfgControl.AdvancedHMI.Controls.Pipe.FittingType.Elbow
        Me.Pipe9.ForeColor = System.Drawing.Color.White
        Me.Pipe9.HighlightColor = System.Drawing.Color.Red
        Me.Pipe9.HighlightKeyCharacter = "!"
        Me.Pipe9.KeypadText = Nothing
        resources.ApplyResources(Me.Pipe9, "Pipe9")
        Me.Pipe9.Name = "Pipe9"
        Me.Pipe9.NumericFormat = Nothing
        Me.Pipe9.PLCAddressKeypad = ""
        Me.Pipe9.PLCAddressRotate = ""
        Me.Pipe9.PLCAddressText = ""
        Me.Pipe9.PLCAddressVisible = ""
        Me.Pipe9.Rotation = System.Drawing.RotateFlipType.RotateNoneFlipXY
        Me.Pipe9.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Pipe9.TextPrefix = Nothing
        Me.Pipe9.TextSuffix = Nothing
        '
        'BasicLabel18
        '
        resources.ApplyResources(Me.BasicLabel18, "BasicLabel18")
        Me.BasicLabel18.BackColor = System.Drawing.Color.Aquamarine
        Me.BasicLabel18.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.BasicLabel18.ComComponent = Me.OpcDaCom1
        Me.BasicLabel18.DisplayAsTime = False
        Me.BasicLabel18.ForeColor = System.Drawing.Color.Black
        Me.BasicLabel18.Highlight = False
        Me.BasicLabel18.HighlightColor = System.Drawing.Color.Red
        Me.BasicLabel18.HighlightForeColor = System.Drawing.Color.White
        Me.BasicLabel18.HighlightKeyCharacter = "!"
        Me.BasicLabel18.InterpretValueAsBCD = False
        Me.BasicLabel18.KeypadAlphaNumeric = False
        Me.BasicLabel18.KeypadFont = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.BasicLabel18.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.BasicLabel18.KeypadMaxValue = 0R
        Me.BasicLabel18.KeypadMinValue = 0R
        Me.BasicLabel18.KeypadScaleFactor = 1.0R
        Me.BasicLabel18.KeypadShowCurrentValue = False
        Me.BasicLabel18.KeypadText = Nothing
        Me.BasicLabel18.KeypadWidth = 300
        Me.BasicLabel18.Name = "BasicLabel18"
        Me.BasicLabel18.NumericFormat = Nothing
        Me.BasicLabel18.PLCAddressKeypad = ""
        Me.BasicLabel18.PollRate = 0
        Me.BasicLabel18.Value = "WATER SOURCE"
        Me.BasicLabel18.ValueLeftPadCharacter = Global.Microsoft.VisualBasic.ChrW(32)
        Me.BasicLabel18.ValueLeftPadLength = 0
        Me.BasicLabel18.ValuePrefix = Nothing
        Me.BasicLabel18.ValueScaleFactor = 1.0R
        Me.BasicLabel18.ValueSuffix = Nothing
        Me.BasicLabel18.ValueToSubtractFrom = 0!
        '
        'PilotLight5
        '
        Me.PilotLight5.BackColor = System.Drawing.Color.Black
        Me.PilotLight5.Blink = False
        Me.PilotLight5.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight5, "PilotLight5")
        Me.PilotLight5.ForeColor = System.Drawing.Color.Black
        Me.PilotLight5.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight5.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight5.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight5.Name = "PilotLight5"
        Me.PilotLight5.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight5.PLCAddressClick = "B3:0/11"
        Me.PilotLight5.PLCAddressText = ""
        Me.PilotLight5.PLCAddressValue = "B3:0/11"
        Me.PilotLight5.PLCAddressVisible = ""
        Me.PilotLight5.TabStop = False
        Me.PilotLight5.Tag = "ALARM_SILENCE"
        Me.PilotLight5.Value = False
        Me.PilotLight5.ValueToWrite = 0
        '
        'PilotLight6
        '
        Me.PilotLight6.BackColor = System.Drawing.Color.Black
        Me.PilotLight6.Blink = False
        Me.PilotLight6.ComComponent = Me.OpcDaCom1
        resources.ApplyResources(Me.PilotLight6, "PilotLight6")
        Me.PilotLight6.ForeColor = System.Drawing.Color.Black
        Me.PilotLight6.LegendPlate = MfgControl.AdvancedHMI.Controls.PilotLight.LegendPlates.Large
        Me.PilotLight6.LightColor = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight6.LightColorOff = MfgControl.AdvancedHMI.Controls.PilotLight.LightColors.Red
        Me.PilotLight6.Name = "PilotLight6"
        Me.PilotLight6.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.PilotLight6.PLCAddressClick = "B3:0/9"
        Me.PilotLight6.PLCAddressText = ""
        Me.PilotLight6.PLCAddressValue = "B3:0/9"
        Me.PilotLight6.PLCAddressVisible = ""
        Me.PilotLight6.TabStop = False
        Me.PilotLight6.Tag = "ALARM_RESET"
        Me.PilotLight6.Value = False
        Me.PilotLight6.ValueToWrite = 0
        '
        'SoundPlayer1
        '
        Me.SoundPlayer1.ComComponent = Me.OpcDaCom1
        Me.SoundPlayer1.Enabled = True
        Me.SoundPlayer1.FileFolder = "C:\Users\chand\Downloads"
        Me.SoundPlayer1.PLCAddressValue = CType(resources.GetObject("SoundPlayer1.PLCAddressValue"), MfgControl.AdvancedHMI.Drivers.PLCAddressItem)
        Me.SoundPlayer1.SoundFileName = "ALARM.wav"
        Me.SoundPlayer1.TriggerType = AdvancedHMIControls.SoundPlayer.TriggerTypeOptions.PositiveChange
        Me.SoundPlayer1.Value = Nothing
        '
        'WATER_TANK
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.Controls.Add(Me.PilotLight6)
        Me.Controls.Add(Me.PilotLight5)
        Me.Controls.Add(Me.BasicLabel18)
        Me.Controls.Add(Me.Pipe9)
        Me.Controls.Add(Me.BasicLabel16)
        Me.Controls.Add(Me.BasicLabel17)
        Me.Controls.Add(Me.Pipe8)
        Me.Controls.Add(Me.Pipe7)
        Me.Controls.Add(Me.BasicLabel15)
        Me.Controls.Add(Me.Pipe6)
        Me.Controls.Add(Me.BasicLabel14)
        Me.Controls.Add(Me.BasicLabel13)
        Me.Controls.Add(Me.BasicLabel12)
        Me.Controls.Add(Me.BasicLabel11)
        Me.Controls.Add(Me.BasicLabel10)
        Me.Controls.Add(Me.BasicLabel9)
        Me.Controls.Add(Me.BasicLabel8)
        Me.Controls.Add(Me.BasicIndicator3)
        Me.Controls.Add(Me.BasicIndicator2)
        Me.Controls.Add(Me.BasicIndicator1)
        Me.Controls.Add(Me.BasicLabel6)
        Me.Controls.Add(Me.BasicLabel5)
        Me.Controls.Add(Me.BasicLabel4)
        Me.Controls.Add(Me.BasicLabel7)
        Me.Controls.Add(Me.BasicLabel3)
        Me.Controls.Add(Me.BasicLabel2)
        Me.Controls.Add(Me.BasicLabel1)
        Me.Controls.Add(Me.Pipe5)
        Me.Controls.Add(Me.Pipe2)
        Me.Controls.Add(Me.Pipe4)
        Me.Controls.Add(Me.Pipe3)
        Me.Controls.Add(Me.BarMeter1)
        Me.Controls.Add(Me.Pipe1)
        Me.Controls.Add(Me.Tank1)
        Me.Controls.Add(Me.PilotLight4)
        Me.Controls.Add(Me.PilotLight3)
        Me.Controls.Add(Me.PilotLight2)
        Me.Controls.Add(Me.PilotLight1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.WaterPump1)
        Me.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Name = "WATER_TANK"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarMeter1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SoundPlayer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents WaterPump1 As AdvancedHMIControls.WaterPump
    Friend WithEvents PilotLight1 As AdvancedHMIControls.PilotLight
    Friend WithEvents PilotLight2 As AdvancedHMIControls.PilotLight
    Friend WithEvents PilotLight3 As AdvancedHMIControls.PilotLight
    Friend WithEvents PilotLight4 As AdvancedHMIControls.PilotLight
    Friend WithEvents Tank1 As AdvancedHMIControls.Tank
    Friend WithEvents Pipe1 As AdvancedHMIControls.Pipe
    Friend WithEvents OpcDaCom1 As AdvancedHMIDrivers.OpcDaCom
    Friend WithEvents BarMeter1 As AdvancedHMIControls.BarMeter
    Friend WithEvents Pipe3 As AdvancedHMIControls.Pipe
    Friend WithEvents Pipe4 As AdvancedHMIControls.Pipe
    Friend WithEvents Pipe2 As AdvancedHMIControls.Pipe
    Friend WithEvents Pipe5 As AdvancedHMIControls.Pipe
    Friend WithEvents BasicLabel3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel6 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel7 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicIndicator3 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicIndicator2 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicIndicator1 As AdvancedHMIControls.BasicIndicator
    Friend WithEvents BasicLabel9 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel8 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel10 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel11 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel14 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel13 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel12 As AdvancedHMIControls.BasicLabel
    Friend WithEvents BasicLabel15 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Pipe6 As AdvancedHMIControls.Pipe
    Friend WithEvents Pipe7 As AdvancedHMIControls.Pipe
    Friend WithEvents BasicLabel17 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Pipe8 As AdvancedHMIControls.Pipe
    Friend WithEvents BasicLabel18 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Pipe9 As AdvancedHMIControls.Pipe
    Friend WithEvents BasicLabel16 As AdvancedHMIControls.BasicLabel
    Friend WithEvents PilotLight6 As AdvancedHMIControls.PilotLight
    Friend WithEvents PilotLight5 As AdvancedHMIControls.PilotLight
    Friend WithEvents SoundPlayer1 As AdvancedHMIControls.SoundPlayer
End Class
