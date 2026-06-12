using Microsoft.Data.SqlClient;

public class ShippingManager
{
    public string ProcessShipment(int orderId, string carrierId, string shippingType, double weight, string destination)
    {
        SqlConnection conn = new SqlConnection("Server=myserver;Database=shipping;User Id=admin;Password=secret123;");
        conn.Open();

        SqlCommand orderCmd = new SqlCommand("SELECT * FROM orders WHERE id = " + orderId, conn);
        SqlDataReader orderReader = orderCmd.ExecuteReader();

        if (!orderReader.Read())
        {
            conn.Close();
            return "Order not found";
        }

        string orderStatus = orderReader["status"].ToString();
        double orderValue = (double)orderReader["value"];
        string customerEmail = orderReader["customer_email"].ToString();
        orderReader.Close();

        if (orderStatus != "pending")
        {
            conn.Close();
            return "Order is not in pending status";
        }

        SqlCommand carrierCmd = new SqlCommand("SELECT * FROM carriers WHERE id = '" + carrierId + "'", conn);
        SqlDataReader carrierReader = carrierCmd.ExecuteReader();

        if (!carrierReader.Read())
        {
            conn.Close();
            return "Carrier not found";
        }

        bool isActive = (bool)carrierReader["is_active"];
        double baseRate = (double)carrierReader["base_rate"];
        string carrierName = carrierReader["name"].ToString();
        carrierReader.Close();

        if (!isActive)
        {
            conn.Close();
            return "Carrier is not active";
        }

        double shippingCost = 0;

        if (shippingType == "standard")
        {
            shippingCost = baseRate * weight;
        }
        else if (shippingType == "express")
        {
            shippingCost = baseRate * weight * 1.5;
        }
        else if (shippingType == "overnight")
        {
            shippingCost = baseRate * weight * 2.0;
        }

        if (destination == "international")
        {
            shippingCost = shippingCost * 1.3;
        }

        if (orderValue > 1000)
        {
            shippingCost = shippingCost * 0.9;
        }
        else if (orderValue > 500)
        {
            shippingCost = shippingCost * 0.95;
        }

        SqlCommand updateOrder = new SqlCommand("UPDATE orders SET status = 'processing' WHERE id = " + orderId, conn);
        updateOrder.ExecuteNonQuery();

        SqlCommand insertShipment = new SqlCommand("INSERT INTO shipments (order_id, carrier_id, shipping_type, weight, destination, shipping_cost, status, created_at) VALUES (" + orderId + ", '" + carrierId + "', '" + shippingType + "', " + weight + ", '" + destination + "', " + shippingCost + ", 'created', '" + DateTime.Now + "')", conn);
        insertShipment.ExecuteNonQuery();

        Console.WriteLine("Shipment created for order " + orderId + " carrier " + carrierName + " type " + shippingType + " destination " + destination + " cost " + shippingCost);

        conn.Close();
        return "Shipment created successfully. Cost: " + shippingCost;
    }
}