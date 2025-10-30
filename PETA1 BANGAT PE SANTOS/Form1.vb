Public Class Form1
    Dim quantity As Double
    Dim total As Double
    Dim discount As Double
    Dim discType As String
    Dim discPrice As Double
    Dim discPerc As Double
    Dim pendingAmount As Double
    Dim ticketPrice As Double
    Dim origin As String
    Dim destination As String
    Dim classType As String
    Dim classPrice As Double
    Dim addOn As Double
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        pendingAmount = 0
        quantity = InputBox("Enter the Quantity", 1)

        If rbRecto.Checked And rbDlegarda.Checked Or
            rbLegarda.Checked And rbDpureza.Checked Or
            rbPureza.Checked And rbDrecto.Checked Or
            rbVMapa.Checked And rbDrecto.Checked Or
            rbPureza.Checked And rbDvmapa.Checked Or
            rbLegarda.Checked And rbDrecto.Checked Or
            rbPureza.Checked And rbDlegarda.Checked Or
            rbVMapa.Checked And rbDrecto.Checked Or
            rbJRuiz.Checked And rbDvmapa.Checked Or
            rbJRuiz.Checked And rbDgilmore.Checked Or
            rbGilmore.Checked And rbDjruiz.Checked Or
            rbGilmore.Checked And rbDbetty.Checked Or
            rbBetty.Checked And rbDgilmore.Checked Or
            rbBetty.Checked And rbDcubao.Checked Or
            rbCubao.Checked And rbDanonas.Checked Or
            rbCubao.Checked And rbDbetty.Checked Or
            rbAnonas.Checked And rbDcubao.Checked Or
            rbAnonas.Checked And rbDkatipunan.Checked Or
            rbKatipunan.Checked And rbDanonas.Checked = True Then
            ticketPrice = 15
        ElseIf rbRecto.Checked And rbDpureza.Checked Or
            rbRecto.Checked And rbDvmapa.Checked Or
            rbRecto.Checked And rbDjruiz.Checked Or
            rbLegarda.Checked And rbDvmapa.Checked Or
            rbLegarda.Checked And rbDjruiz.Checked Or
            rbLegarda.Checked And rbDgilmore.Checked Or
            rbPureza.Checked And rbDjruiz.Checked Or
            rbPureza.Checked And rbDgilmore.Checked Or
            rbPureza.Checked And rbDbetty.Checked Or
            rbPureza.Checked And rbDcubao.Checked Or
            rbJRuiz.Checked And rbDpureza.Checked Or
            rbJRuiz.Checked And rbDlegarda.Checked Or
            rbJRuiz.Checked And rbDrecto.Checked Or
            rbJRuiz.Checked And rbDbetty.Checked Or
            rbJRuiz.Checked And rbDcubao.Checked Or
            rbJRuiz.Checked And rbDanonas.Checked Or
            rbJRuiz.Checked And rbDkatipunan.Checked Or
            rbGilmore.Checked And rbDvmapa.Checked Or
            rbGilmore.Checked And rbDpureza.Checked Or
            rbGilmore.Checked And rbDlegarda.Checked Or
            rbGilmore.Checked And rbDcubao.Checked Or
            rbGilmore.Checked And rbDanonas.Checked Or
            rbGilmore.Checked And rbDkatipunan.Checked Or
            rbBetty.Checked And rbDpureza.Checked Or
            rbBetty.Checked And rbDvmapa.Checked Or
            rbBetty.Checked And rbDjruiz.Checked Or
            rbBetty.Checked And rbDanonas.Checked Or
            rbBetty.Checked And rbDkatipunan.Checked Or
            rbBetty.Checked And rbDsantolan.Checked Or
            rbCubao.Checked And rbDpureza.Checked Or
            rbCubao.Checked And rbDvmapa.Checked Or
            rbCubao.Checked And rbDjruiz.Checked Or
            rbCubao.Checked And rbDgilmore.Checked Or
            rbCubao.Checked And rbDsantolan.Checked Or
            rbCubao.Checked And rbDkatipunan.Checked Or
            rbAnonas.Checked And rbDvmapa.Checked Or
            rbAnonas.Checked And rbDjruiz.Checked Or
            rbAnonas.Checked And rbDgilmore.Checked Or
            rbAnonas.Checked And rbDbetty.Checked Or
            rbAnonas.Checked And rbDsantolan.Checked Or
            rbAnonas.Checked And rbDmarikina.Checked Or
            rbKatipunan.Checked And rbDjruiz.Checked Or
            rbKatipunan.Checked And rbDgilmore.Checked Or
            rbKatipunan.Checked And rbDbetty.Checked Or
            rbKatipunan.Checked And rbDcubao.Checked Or
            rbKatipunan.Checked And rbDsantolan.Checked Or
            rbKatipunan.Checked And rbDmarikina.Checked Or
            rbSantolan.Checked And rbDbetty.Checked Or
            rbSantolan.Checked And rbDcubao.Checked Or
            rbSantolan.Checked And rbDanonas.Checked Or
            rbSantolan.Checked And rbDkatipunan.Checked Or
            rbSantolan.Checked And rbDantipolo.Checked Or
            rbMarikina.Checked And rbDanonas.Checked Or
            rbMarikina.Checked And rbDkatipunan.Checked Or
            rbMarikina.Checked And rbDantipolo.Checked Or
            rbAntipolo.Checked And rbDsantolan.Checked Or
            rbAntipolo.Checked And rbDmarikina.Checked = True Then
            ticketPrice += 20
        ElseIf rbRecto.Checked And rbDgilmore.Checked Or
            rbRecto.Checked And rbDbetty.Checked Or
            rbRecto.Checked And rbDcubao.Checked Or
            rbRecto.Checked And rbDanonas.Checked Or
            rbLegarda.Checked And rbDbetty.Checked Or
            rbLegarda.Checked And rbDcubao.Checked Or
            rbLegarda.Checked And rbDanonas.Checked Or
            rbLegarda.Checked And rbDkatipunan.Checked Or
            rbPureza.Checked And rbDanonas.Checked Or
            rbPureza.Checked And rbDkatipunan.Checked Or
            rbGilmore.Checked And rbDsantolan.Checked Or
            rbGilmore.Checked And rbDmarikina.Checked Or
            rbBetty.Checked And rbDmarikina.Checked Or
            rbGilmore.Checked And rbDrecto.Checked Or
            rbBetty.Checked And rbDrecto.Checked Or
            rbCubao.Checked And rbDmarikina.Checked Or
            rbCubao.Checked And rbDantipolo.Checked Or
            rbCubao.Checked And rbDlegarda.Checked Or
            rbCubao.Checked And rbDrecto.Checked Or
            rbAnonas.Checked And rbDrecto.Checked Or
            rbAnonas.Checked And rbDlegarda.Checked Or
            rbAnonas.Checked And rbDpureza.Checked Or
            rbAnonas.Checked And rbDantipolo.Checked Or
            rbKatipunan.Checked And rbDlegarda.Checked Or
            rbKatipunan.Checked And rbDpureza.Checked Or
            rbKatipunan.Checked And rbDvmapa.Checked Or
            rbKatipunan.Checked And rbDantipolo.Checked Or
            rbSantolan.Checked And rbDvmapa.Checked Or
            rbSantolan.Checked And rbDjruiz.Checked Or
            rbSantolan.Checked And rbDgilmore.Checked Or
            rbMarikina.Checked And rbDjruiz.Checked Or
            rbMarikina.Checked And rbDbetty.Checked Or
            rbMarikina.Checked And rbDcubao.Checked Or
            rbMarikina.Checked And rbDgilmore.Checked Or
            rbAntipolo.Checked And rbDbetty.Checked Or
            rbAntipolo.Checked And rbDcubao.Checked Or
            rbAntipolo.Checked And rbDanonas.Checked Or
            rbAntipolo.Checked And rbDkatipunan.Checked = True Then
            ticketPrice += 25
        ElseIf rbRecto.Checked And rbDkatipunan.Checked Or
            rbRecto.Checked And rbDsantolan.Checked Or
            rbLegarda.Checked And rbDsantolan.Checked Or
            rbLegarda.Checked And rbDmarikina.Checked Or
            rbPureza.Checked And rbDsantolan.Checked Or
            rbPureza.Checked And rbDmarikina.Checked Or
            rbPureza.Checked And rbDantipolo.Checked Or
            rbJRuiz.Checked And rbDantipolo.Checked Or
            rbGilmore.Checked And rbDantipolo.Checked Or
            rbKatipunan.Checked And rbDrecto.Checked Or
            rbSantolan.Checked And rbDrecto.Checked Or
            rbSantolan.Checked And rbDlegarda.Checked Or
            rbSantolan.Checked And rbDpureza.Checked Or
            rbMarikina.Checked And rbDlegarda.Checked Or
            rbMarikina.Checked And rbDpureza.Checked Or
            rbMarikina.Checked And rbDvmapa.Checked Or
            rbAntipolo.Checked And rbDpureza.Checked Or
            rbAntipolo.Checked And rbDvmapa.Checked Or
            rbAntipolo.Checked And rbDjruiz.Checked Or
            rbAntipolo.Checked And rbDgilmore.Checked = True Then
            ticketPrice += 30
        ElseIf rbRecto.Checked And rbDmarikina.Checked Or
            rbRecto.Checked And rbDantipolo.Checked Or
            rbLegarda.Checked And rbDantipolo.Checked Or
            rbAntipolo.Checked And rbDrecto.Checked Or
            rbAntipolo.Checked And rbDlegarda.Checked Or
            rbAntipolo.Checked And rbDrecto.Checked = True Then
            pendingAmount += 35
        Else ticketPrice = 0
        End If


        If rbRecto.Checked Then
            origin = "Recto"
        ElseIf rbLegarda.Checked Then
            origin = "Legarda"
        ElseIf rbPureza.Checked Then
            origin = "Pureza"
        ElseIf rbVMapa.Checked Then
            origin = "V. Mapa"
        ElseIf rbJRuiz.Checked Then
            origin = "J. Ruiz"
        ElseIf rbGilmore.Checked Then
            origin = "Gilmore"
        ElseIf rbBetty.Checked Then
            origin = "Betty Go-Belmonte"
        ElseIf rbCubao.Checked Then
            origin = "Araneta Center-Cubao"
        ElseIf rbAnonas.Checked Then
            origin = "Anonas"
        ElseIf rbKatipunan.Checked Then
            origin = "Katipunan"
        ElseIf rbSantolan.Checked Then
            origin = "Santolan"
        ElseIf rbMarikina.Checked Then
            origin = "Marikina-Pasig"
        ElseIf rbAntipolo.Checked Then
            origin = "Antipolo"
        End If

        If rbDrecto.Checked Then
            destination = "Recto"
        ElseIf rbDlegarda.Checked Then
            destination = "Legarda"
        ElseIf rbDpureza.Checked Then
            destination = "Pureza"
        ElseIf rbDvmapa.Checked Then
            destination = "V. Mapa"
        ElseIf rbDjruiz.Checked Then
            destination = "J. Ruiz"
        ElseIf rbDgilmore.Checked Then
            destination = "Gilmore"
        ElseIf rbDbetty.Checked Then
            destination = "Betty Go-Belmonte"
        ElseIf rbDcubao.Checked Then
            destination = "Araneta Center-Cubao"
        ElseIf rbDanonas.Checked Then
            destination = "Anonas"
        ElseIf rbDkatipunan.Checked Then
            destination = "Katipunan"
        ElseIf rbDsantolan.Checked Then
            destination = "Santolan"
        ElseIf rbDmarikina.Checked Then
            destination = "Marikina-Pasig"
        ElseIf rbDantipolo.Checked Then
            destination = "Antipolo"
        End If


        If rbStudent.Checked = True Then
            discPerc = 20
            discType = "Student (20%)"
        ElseIf rbSenior.Checked = True Then
            discPerc = 20
            discType = "Senior Citizen (20%)"
        ElseIf rbPwd.Checked = True Then
            discPerc = 10
            discType = "PWD (10%)"
        Else discPerc = 0
            discType = 0
        End If

        If rbReg.Checked = True Then
            classType = "Regular"
            classPrice = 0
        ElseIf rbPrem.Checked = True Then
            classType = "Premium"
            classPrice = 100
        End If

        If cbxBlanket.Checked = True Then
            addOn = 100
        ElseIf cbxMeal.Checked Then
            addOn = 100
        Else addOn = 0
        End If

        pendingAmount = (ticketPrice + classPrice + addOn) * quantity
        discount = (pendingAmount * discPerc) / 100
        total = pendingAmount - discount


        tbxOrigin.Text = origin
        tbxDropoff.Text = destination
        tbxTicketPrice.Text = ticketPrice
        tbxDiscount.Text = discType
        tbxAdd.Text = addOn
        tbxClassType.Text = classType
        tbxDiscPrice.Text = discount
        tbxQuantity.Text = quantity
        tbxPending.Text = pendingAmount
        tbxTotal.Text = total
    End Sub
End Class
