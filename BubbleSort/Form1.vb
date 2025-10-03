'Andrew Stein
'10/13/2022
'The purpose of this program is to sort 10 values the user enters from least to greatest
Option Strict On
Public Class Form1
    Dim dbllistofenteredvalues(9) As Double
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim result As MsgBoxResult = Nothing
        Dim bolloopcondition As Boolean = True
        Dim struserinput As String
        Dim intaccumulator As Integer
        ReDim dbllistofenteredvalues(9)
        'Gets 10 inputs from the user and puts it in an array
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the the values; 10 inputs will be requested", "Bubble Sort", "ex. 1, 2, 3, 4, 5")
                If struserinput = "" Then
                    result = MsgBox("Did you mean to hit cancel?", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                Else
                    If IsNumeric(struserinput) Then
                        dbllistofenteredvalues(intaccumulator) = Convert.ToDouble(struserinput)
                    Else
                        MsgBox("Please enter your value again, make sure it is valid")
                        intaccumulator -= 1
                    End If
                    If intaccumulator = 9 Then
                        bolloopcondition = False
                    Else
                        intaccumulator += 1
                    End If
                End If
            Loop
            lstthevalues.Items.Clear()
            For intcounter = 1 To 10
                lstthevalues.Items.Add(dbllistofenteredvalues(intcounter - 1))
            Next
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
            lstthevalues.Items.Add("Numeric Error")
            bolloopcondition = False
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
            lstthevalues.Items.Add("Overflow Error")
            bolloopcondition = False
        Catch execption As IndexOutOfRangeException
            MsgBox("OutofBounds")
            lstthevalues.Items.Add("OutofBounds Error")
            bolloopcondition = False
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
            lstthevalues.Items.Add("Unknown Error")
            bolloopcondition = False
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnMySort.Click
        Dim dblswitchingvariable As Double
        Dim intaccumulator As Integer
        Dim intnumberofinternalloop As Integer = 9
        Try
            For intcounter = 1 To 10
                intaccumulator = 0
                For intinteriorloop = 1 To intnumberofinternalloop
                    If dbllistofenteredvalues(intaccumulator) >= dbllistofenteredvalues(intaccumulator + 1) Then
                        'switches variables
                        dblswitchingvariable = dbllistofenteredvalues(intaccumulator)
                        dbllistofenteredvalues(intaccumulator) = dbllistofenteredvalues(intaccumulator + 1)
                        dbllistofenteredvalues(intaccumulator + 1) = dblswitchingvariable
                        intaccumulator += 1
                    Else
                        intaccumulator += 1
                    End If
                Next
                intnumberofinternalloop -= 1
            Next
            lstsortedvalues.Items.Clear()
            For intcounter = 1 To 10
                lstsortedvalues.Items.Add(dbllistofenteredvalues(intcounter - 1))
            Next
        Catch execption As IndexOutOfRangeException
            MsgBox("OutofBounds")
            lstthevalues.Items.Add("OutofBounds Error")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        lstthevalues.Items.Add("Unknown Error")
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnDotSort.Click
        Array.Sort(dbllistofenteredvalues)
        lstsortedvalues.Items.Clear()
        For intcounter = 1 To 10
            lstsortedvalues.Items.Add(dbllistofenteredvalues(intcounter - 1))
        Next
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        lstsortedvalues.Items.Clear()
        lstthevalues.Items.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class

'Input: 3,6,0,2,5,4,1,7,9,8

'Output: 0,1,2,3,4,5,6,7,8,9