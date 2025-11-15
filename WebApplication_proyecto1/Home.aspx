<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="WebApplication_proyecto1.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Calculadora</title>

    <style>
        body 
        {
            background-color: #F3E8FF; 
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>

            <h1 style="color:#7BBFF4;">Calculadora</h1>
            <br />

            <asp:Label ID="lbResultado" runat="server" Text="" ForeColor="#FF7BB5"></asp:Label>
            <br /><br />

            <asp:Label ID="LbNum1" runat="server" Text="Número 1:" ForeColor="#D28BCF"></asp:Label>
            <asp:TextBox ID="tvalor1" runat="server"></asp:TextBox>
            <br />

            <asp:Label ID="LbNum2" runat="server" Text="Número 2:" ForeColor="#7BBFF4"></asp:Label>
            <asp:TextBox ID="tvalor2" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Label ID="LbOperacion" runat="server" Text="Operación:" ForeColor="#D28BCF"></asp:Label>

            <asp:DropDownList ID="ddlOperacion" runat="server" 
                  style="color:#7BBFF4; font-weight:bold;">

                <asp:ListItem Text="Suma" Value="suma"></asp:ListItem>
                <asp:ListItem Text="Resta" Value="resta"></asp:ListItem>
                <asp:ListItem Text="Multiplicación" Value="multiplicacion"></asp:ListItem>
                <asp:ListItem Text="División" Value="division"></asp:ListItem>
                <asp:ListItem Text="Potencia 2" Value="potencia2"></asp:ListItem>
                <asp:ListItem Text="Potencia 3" Value="potencia3"></asp:ListItem>
                <asp:ListItem Text="Raíz cuadrada" Value="raiz"></asp:ListItem>
                <asp:ListItem Text="Factorial" Value="factorial"></asp:ListItem>
                <asp:ListItem Text="Fibonacci" Value="fibonacci"></asp:ListItem>
            </asp:DropDownList>

            <br /><br />
            <asp:Button ID="btCalcular" runat="server" Text="Calcular" OnClick="btCalcular_Click" />
        </div>
    </form>
</body>
</html>