import { Routes, Route } from "react-router-dom";
import Layout from "./components/Layout";
import Home from "./pages/Home";
import EquipmentSetDefinition from "./pages/EquipmentSetDefinition";
import CreateEquipmentSet from "./pages/CreateEquipmentSet";
import ResourceScheduling from "./pages/ResourceScheduling";
import EquipmentScheduling from "./pages/EquipmentScheduling";
import IdleTools from "./pages/IdleTools";
import SkuCa from "./pages/SkuCa";

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="equipment-set-definition" element={<EquipmentSetDefinition />} />
        <Route path="create-equipment-set" element={<CreateEquipmentSet />} />
        <Route path="resource-scheduling" element={<ResourceScheduling />} />
        <Route path="equipment-scheduling" element={<EquipmentScheduling />} />
        <Route path="idle-tools" element={<IdleTools />} />
        <Route path="sku-ca" element={<SkuCa />} />
      </Route>
    </Routes>
  );
}
